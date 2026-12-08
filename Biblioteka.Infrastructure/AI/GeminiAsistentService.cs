using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Biblioteka.Application.Features.Knjige;
using Biblioteka.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Biblioteka.Infrastructure.AI;

public class GeminiAsistentService : IAsistentBibliotekeService
{
    private readonly HttpClient _httpClient;
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly string _apiKey;
    private const string Model = "gemini-3.5-flash-lite";

    public GeminiAsistentService(
        HttpClient httpClient,
        IMediator mediator,
        IUnitOfWork unitOfWork,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _apiKey = configuration["Gemini:ApiKey"]
            ?? throw new InvalidOperationException("Nije podešen Gemini:ApiKey u konfiguraciji.");
    }

    public async Task<string> OdgovoriNaUpitAsync(string pitanje, CancellationToken cancellationToken = default)
    {
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{Model}:generateContent?key={_apiKey}";

        var tools = new[]
        {
            new
            {
                functionDeclarations = new[]
                {
                    new
                    {
                        name = "pretrazi_knjige",
                        description = "Pretražuje katalog knjiga u biblioteci po naslovu, žanru, autoru i dostupnosti slobodnih primeraka.",
                        parameters = new
                        {
                            type = "OBJECT",
                            properties = new
                            {
                                naslov = new { type = "STRING", description = "Deo ili ceo naslov knjige." },
                                zanr = new { type = "STRING", description = "Naziv žanra, npr. Klasik, Fantastika, Triler, Horor, Romansa, Distopija, Drama, Filozofska fikcija." },
                                autor = new { type = "STRING", description = "Ime ili prezime autora, npr. Jane Austen, Stephen King, Dostojevski." },
                                samoSlobodne = new { type = "BOOLEAN", description = "True ako se traže samo knjige koje imaju bar jedan slobodan primerak." }
                            }
                        }
                    }
                }
            }
        };

        var contents = new List<object>
        {
            new
            {
                role = "user",
                parts = new object[]
                {
                    new { text = $"Ti si ljubazan asistent biblioteke. Odgovaraj jasno na srpskom/hrvatskom jeziku i oslanjaj se isključivo na podatke iz baze kada pretražuješ knjige. Pitanje korisnika: {pitanje}" }
                }
            }
        };

        var payload = new
        {
            contents,
            tools
        };

        using var response = await PosaljiSaRetryAsync(url, payload, cancellationToken);
        var geminiResponse = await response.Content.ReadFromJsonAsync<GeminiResponse>(cancellationToken);
        var candidate = geminiResponse?.Candidates?.FirstOrDefault();
        var parts = candidate?.Content?.Parts ?? new List<GeminiPart>();

        var functionCallPart = parts.FirstOrDefault(p => p.FunctionCall is not null);
        if (functionCallPart?.FunctionCall is null)
        {
            return parts.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Text))?.Text
                ?? "Nisam uspela da formulišem odgovor.";
        }

        var modelPart = new Dictionary<string, object>
        {
            ["functionCall"] = new
            {
                name = functionCallPart.FunctionCall.Name,
                args = functionCallPart.FunctionCall.Args
            }
        };

        if (!string.IsNullOrWhiteSpace(functionCallPart.ThoughtSignature))
        {
            modelPart["thoughtSignature"] = functionCallPart.ThoughtSignature;
        }

        contents.Add(new
        {
            role = "model",
            parts = new object[] { modelPart }
        });

        var rezultatFunkcije = await IzvrsiFunkcijuAsync(functionCallPart.FunctionCall, cancellationToken);

        contents.Add(new
        {
            role = "user",
            parts = new object[]
            {
                new
                {
                    functionResponse = new
                    {
                        name = functionCallPart.FunctionCall.Name,
                        response = new
                        {
                            result = rezultatFunkcije
                        }
                    }
                }
            }
        });

        var followUpPayload = new
        {
            contents,
            tools
        };

        using var followUpResponse = await PosaljiSaRetryAsync(url, followUpPayload, cancellationToken);
        var finalGeminiResponse = await followUpResponse.Content.ReadFromJsonAsync<GeminiResponse>(cancellationToken);
        var finalText = finalGeminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts
            ?.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Text))?.Text;

        if (!string.IsNullOrWhiteSpace(finalText))
            return finalText;

        if (rezultatFunkcije is not null)
        {
            var json = JsonSerializer.Serialize(rezultatFunkcije);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("knjige", out var knjigeElem) &&
                knjigeElem.ValueKind == JsonValueKind.Array &&
                knjigeElem.GetArrayLength() > 0)
            {
                var stavke = new List<string>();
                foreach (var k in knjigeElem.EnumerateArray())
                {
                    var naslov = k.TryGetProperty("Naslov", out var n) ? n.GetString() : "Nepoznat naslov";
                    var autor = k.TryGetProperty("Autor", out var a) ? a.GetString() : "Nepoznat autor";
                    var zanr = k.TryGetProperty("Zanr", out var z) ? z.GetString() : "Nepoznat žanr";
                    var slobodno = k.TryGetProperty("SlobodnoPrimeraka", out var s) && s.TryGetInt32(out var sv) ? sv : 0;
                    var ukupno = k.TryGetProperty("UkupnoPrimeraka", out var u) && u.TryGetInt32(out var uv) ? uv : 0;
                    stavke.Add($"- {naslov} ({autor}, {zanr}) — slobodno: {slobodno}/{ukupno}");
                }

                return "Pronađene knjige u katalogu:\n" + string.Join("\n", stavke);
            }
        }

        return "Po zadatim kriterijumima trenutno nema pronađenih knjiga.";
    }

    private async Task<HttpResponseMessage> PosaljiSaRetryAsync(
        string url,
        object payload,
        CancellationToken cancellationToken)
    {
        int[] cekanjaMs = [1500, 3000, 5000];
        HttpResponseMessage? poslednjiOdgovor = null;

        for (int pokusaj = 0; pokusaj <= cekanjaMs.Length; pokusaj++)
        {
            poslednjiOdgovor?.Dispose();
            poslednjiOdgovor = await _httpClient.PostAsJsonAsync(url, payload, cancellationToken);

            if (poslednjiOdgovor.IsSuccessStatusCode)
                return poslednjiOdgovor;

            int kod = (int)poslednjiOdgovor.StatusCode;
            bool privremenaGreska = kod == 503 || kod == 429;

            if (!privremenaGreska || pokusaj == cekanjaMs.Length)
            {
                var greskaBody = await poslednjiOdgovor.Content.ReadAsStringAsync(cancellationToken);
                poslednjiOdgovor.Dispose();
                throw new HttpRequestException($"Gemini API greška ({kod}): {greskaBody}");
            }

            await Task.Delay(cekanjaMs[pokusaj], cancellationToken);
        }

        throw new HttpRequestException("Gemini API nije odgovorio.");
    }

    private async Task<object> IzvrsiFunkcijuAsync(GeminiFunctionCall call, CancellationToken cancellationToken)
    {
        if (call.Name != "pretrazi_knjige")
            return new { greska = $"Nepoznata funkcija: {call.Name}" };

        var args = call.Args;
        string? naslov = GetStringArg(args, "naslov");
        string? zanrNaziv = GetStringArg(args, "zanr");
        string? autorNaziv = GetStringArg(args, "autor");
        bool samoSlobodne = GetBoolArg(args, "samoSlobodne");

        int? zanrId = null;
        if (!string.IsNullOrWhiteSpace(zanrNaziv))
        {
            var zanrovi = await _unitOfWork.Zanrovi.GetAllAsync(cancellationToken);
            var kandidati = zanrNaziv
                .Split(new[] { " ili ", " or ", ",", "/", ";" }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            zanrId = zanrovi
                .FirstOrDefault(z => kandidati.Any(k => z.Naziv.Contains(k, StringComparison.OrdinalIgnoreCase)))?.Id;
        }

        int? autorId = null;
        if (!string.IsNullOrWhiteSpace(autorNaziv))
        {
            var autori = await _unitOfWork.Autori.GetAllAsync(cancellationToken);
            autorId = autori
                .FirstOrDefault(a =>
                    $"{a.Ime} {a.Prezime}".Contains(autorNaziv, StringComparison.OrdinalIgnoreCase) ||
                    a.Prezime.Contains(autorNaziv, StringComparison.OrdinalIgnoreCase) ||
                    a.Ime.Contains(autorNaziv, StringComparison.OrdinalIgnoreCase))?.Id;
        }

        var knjige = await _mediator.Send(
            new PretraziKnjigeQuery(naslov, zanrId, autorId, samoSlobodne),
            cancellationToken);

        return new
        {
            brojPronadjenih = knjige.Count,
            knjige = knjige.Select(k => new
            {
                k.Naslov,
                Autor = k.AutorPunoIme,
                Zanr = k.ZanrNaziv,
                k.GodinaIzdanja,
                k.SlobodnoPrimeraka,
                k.UkupnoPrimeraka
            })
        };
    }

    private static string? GetStringArg(Dictionary<string, JsonElement>? args, string key)
    {
        if (args is null || !args.TryGetValue(key, out var el))
            return null;

        return el.ValueKind == JsonValueKind.String ? el.GetString() : null;
    }

    private static bool GetBoolArg(Dictionary<string, JsonElement>? args, string key)
    {
        if (args is null || !args.TryGetValue(key, out var el))
            return false;

        return el.ValueKind == JsonValueKind.True ||
               (el.ValueKind == JsonValueKind.String && bool.TryParse(el.GetString(), out var b) && b);
    }

    private sealed class GeminiResponse
    {
        [JsonPropertyName("candidates")]
        public List<GeminiCandidate>? Candidates { get; set; }
    }

    private sealed class GeminiCandidate
    {
        [JsonPropertyName("content")]
        public GeminiContent? Content { get; set; }
    }

    private sealed class GeminiContent
    {
        [JsonPropertyName("parts")]
        public List<GeminiPart>? Parts { get; set; }
    }

    private sealed class GeminiPart
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("functionCall")]
        public GeminiFunctionCall? FunctionCall { get; set; }

        [JsonPropertyName("thoughtSignature")]
        public string? ThoughtSignature { get; set; }
    }

    private sealed class GeminiFunctionCall
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("args")]
        public Dictionary<string, JsonElement>? Args { get; set; }
    }
}