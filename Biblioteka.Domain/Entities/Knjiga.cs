namespace Biblioteka.Domain.Entities;

public class Knjiga
{
    public int Id { get; set; }
    public string Naslov { get; set; } = string.Empty;
    public int GodinaIzdanja { get; set; }
    public int UkupnoPrimeraka { get; set; }
    public int SlobodnoPrimeraka { get; set; }

    public int ZanrId { get; set; }
    public Zanr Zanr { get; set; } = null!;

    public int AutorId { get; set; }
    public Autor Autor { get; set; } = null!;

    public ICollection<Pozajmica> Pozajmice { get; set; } = new List<Pozajmica>();
}