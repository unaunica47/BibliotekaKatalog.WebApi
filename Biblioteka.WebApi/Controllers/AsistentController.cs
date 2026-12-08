using Biblioteka.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteka.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistentController : ControllerBase
{
    private readonly IAsistentBibliotekeService _asistentService;

    public AsistentController(IAsistentBibliotekeService asistentService)
    {
        _asistentService = asistentService;
    }

    public record UpitZaAsistentaRequest(string Pitanje);
    public record OdgovorAsistentaDto(string Odgovor);

    [Authorize]
    [HttpPost("upit")]
    public async Task<ActionResult<OdgovorAsistentaDto>> PostaviPitanje(
        [FromBody] UpitZaAsistentaRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Pitanje))
            return BadRequest("Pitanje ne može biti prazno.");

        try
        {
            var odgovor = await _asistentService.OdgovoriNaUpitAsync(request.Pitanje, cancellationToken);
            return Ok(new OdgovorAsistentaDto(odgovor));
        }
        catch (HttpRequestException ex) when (ex.Message.Contains("(503)") || ex.Message.Contains("(429)"))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                "Gemini servis je trenutno preopterećen ili ograničen. Pokušaj ponovo za nekoliko sekundi.");
        }
    }
}