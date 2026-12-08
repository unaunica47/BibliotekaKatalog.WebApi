using System.Linq.Expressions;
using Biblioteka.Application.Interfaces;
using Biblioteka.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BibliotekaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(BibliotekaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _dbSet.FindAsync(new object[] { id }, cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await _dbSet.AddAsync(entity, cancellationToken);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Remove(T entity)
        => _dbSet.Remove(entity);
}