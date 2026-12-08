namespace Biblioteka.Domain.Entities;

public class Zanr
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;

    public ICollection<Knjiga> Knjige { get; set; } = new List<Knjiga>();
}