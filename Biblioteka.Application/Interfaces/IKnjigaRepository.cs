using Biblioteka.Domain.Entities;

namespace Biblioteka.Application.Interfaces;

public interface IKnjigaRepository : IRepository<Knjiga>
{
    Task<IReadOnlyList<Knjiga>> PretraziKnjigeAsync(
        string? naslov,
        int? zanrId,
        int? autorId,
        bool samoSlobodne,
        CancellationToken cancellationToken = default);
}