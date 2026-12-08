namespace Biblioteka.Domain.Entities;

public class Autor
{
    public int Id { get; set; }
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;

    public ICollection<Knjiga> Knjige { get; set; } = new List<Knjiga>();
}