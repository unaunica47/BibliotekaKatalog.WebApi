namespace Biblioteka.Domain.Entities;

public class Pozajmica
{
    public int Id { get; set; }

    public string KorisnikId { get; set; } = string.Empty;

    public int KnjigaId { get; set; }
    public Knjiga Knjiga { get; set; } = null!;

    public DateTime DatumPozajmice { get; set; }
    public DateTime RokVracanja { get; set; }
    public DateTime? DatumVracanja { get; set; }
}