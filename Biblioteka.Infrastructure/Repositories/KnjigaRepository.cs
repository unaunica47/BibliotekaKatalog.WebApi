using Biblioteka.Application.Interfaces;
using Biblioteka.Domain.Entities;
using Biblioteka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Infrastructure.Repositories;

public class KnjigaRepository : Repository<Knjiga>, IKnjigaRepository
{
    public KnjigaRepository(BibliotekaDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Knjiga>> PretraziKnjigeAsync(
        string? naslov,
        int? zanrId,
        int? autorId,
        bool samoSlobodne,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(k => k.Zanr)
            .Include(k => k.Autor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(naslov))
            query = query.Where(k => k.Naslov.Contains(naslov));

        if (zanrId.HasValue)
            query = query.Where(k => k.ZanrId == zanrId.Value);

        if (autorId.HasValue)
            query = query.Where(k => k.AutorId == autorId.Value);

        if (samoSlobodne)
            query = query.Where(k => k.SlobodnoPrimeraka > 0);

        return await query.OrderBy(k => k.Naslov).ToListAsync(cancellationToken);
    }
}