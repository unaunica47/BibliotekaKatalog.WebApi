using Biblioteka.Application.Interfaces;
using Biblioteka.Domain.Entities;
using Biblioteka.Infrastructure.Persistence;

namespace Biblioteka.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly BibliotekaDbContext _context;
    private IRepository<Zanr>? _zanrovi;
    private IRepository<Autor>? _autori;
    private IKnjigaRepository? _knjige;
    private IRepository<Pozajmica>? _pozajmice;

    public UnitOfWork(BibliotekaDbContext context)
    {
        _context = context;
    }

    public IRepository<Zanr> Zanrovi => _zanrovi ??= new Repository<Zanr>(_context);
    public IRepository<Autor> Autori => _autori ??= new Repository<Autor>(_context);
    public IKnjigaRepository Knjige => _knjige ??= new KnjigaRepository(_context);
    public IRepository<Pozajmica> Pozajmice => _pozajmice ??= new Repository<Pozajmica>(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);
}