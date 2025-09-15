using System;
using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Interfaces;

public interface IGenericRepository<T, TId>  where T : BaseEntity<TId>
{
    // READ
    ValueTask<T?> GetByIdAsync(TId id, CancellationToken ct = default);
    Task<List<T>> GetAllAsync(bool asNoTracking = true, CancellationToken ct = default);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, bool asNoTracking = true, CancellationToken ct = default);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken ct = default);

    // WRITE
    Task AddAsync(T entity, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);

    // Avanzado (consultas personalizadas)
    IQueryable<T> AsQueryable(bool asNoTracking = true);
}