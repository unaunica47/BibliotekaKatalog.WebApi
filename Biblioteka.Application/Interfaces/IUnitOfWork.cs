namespace Biblioteka.Application.Interfaces;

using Biblioteka.Domain.Entities;

public interface IUnitOfWork
{
    IRepository<Zanr> Zanrovi { get; }
    IRepository<Autor> Autori { get; }
    IKnjigaRepository Knjige { get; }
    IRepository<Pozajmica> Pozajmice { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}