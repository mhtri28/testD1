using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Infrastructure.Repositories;

public class EfRepository<T>(DbContext db) : IRepository<T> where T : Base {
  protected readonly DbSet<T> Set = db.Set<T>();

  public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default) {
    return await Set.FindAsync([id], ct);
  }

  public async Task<List<T>> GetAllAsync(CancellationToken ct = default) {
    return await Set.ToListAsync(ct);
  }

  public async Task<List<T>> GetByCriteriaAsync(Expression<Func<T, bool>> criteria, CancellationToken ct = default) {
    return await Set.Where(criteria).ToListAsync(ct);
  }

  public async Task<T> AddAsync(T domain, CancellationToken ct = default) {
    await Set.AddAsync(domain, ct);
    await db.SaveChangesAsync(ct);
    return domain;
  }

  public async Task UpdateAsync(T entity, CancellationToken ct = default) {
    Set.Update(entity);
    await db.SaveChangesAsync(ct);
  }

  public async Task DeleteAsync(T entity, CancellationToken ct = default) {
    Set.Remove(entity);
    await db.SaveChangesAsync(ct);
  }
}