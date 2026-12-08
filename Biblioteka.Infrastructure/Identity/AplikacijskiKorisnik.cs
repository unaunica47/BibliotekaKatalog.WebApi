using Biblioteka.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Biblioteka.Infrastructure.Identity;

public class AplikacijskiKorisnik : IdentityUser
{
    public string Ime { get; set; } = string.Empty;
    public string Prezime { get; set; } = string.Empty;

    public ICollection<Pozajmica> Pozajmice { get; set; } = new List<Pozajmica>();
}