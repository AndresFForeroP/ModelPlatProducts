using System;
using System.Linq.Expressions;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenericRepository<T, TId> : IGenericRepository<T, TId> where T : BaseEntity<TId>
{
    protected readonly MPPDbcontext _db;
    protected DbSet<T> Set => _db.Set<T>();

    public GenericRepository(MPPDbcontext db) => _db = db;

    public async ValueTask<T?> GetByIdAsync(TId id, CancellationToken ct = default)
        => await Set.FindAsync([id], ct);

    public async Task<List<T>> GetAllAsync(bool asNoTracking = true, CancellationToken ct = default)
        => asNoTracking ? await Set.AsNoTracking().ToListAsync(ct)
                        : await Set.ToListAsync(ct);

    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, bool asNoTracking = true, CancellationToken ct = default)
        => asNoTracking ? Set.AsNoTracking().Where(predicate).ToListAsync(ct)
                        : Set.Where(predicate).ToListAsync(ct);

    public Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => Set.AsNoTracking().AnyAsync(predicate, ct);

    public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default)
        => predicate is null ? Set.CountAsync(ct) : Set.CountAsync(predicate, ct);

    public Task AddAsync(T entity, CancellationToken ct = default)
        => Set.AddAsync(entity, ct).AsTask();

    public Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default)
        => Set.AddRangeAsync(entities, ct);

    public void Update(T entity) => Set.Update(entity);
    public void Remove(T entity) => Set.Remove(entity);
    public void RemoveRange(IEnumerable<T> entities) => Set.RemoveRange(entities);

    public IQueryable<T> AsQueryable(bool asNoTracking = true)
        => asNoTracking ? Set.AsNoTracking() : Set;
}