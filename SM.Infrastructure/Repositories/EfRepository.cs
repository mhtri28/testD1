using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Exceptions;

namespace SM.Infrastructure.Repositories;

public class EfRepository<T>(DbContext db) : IRepository<T> where T : Base {
  protected readonly DbSet<T> Set = db.Set<T>();

  public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default) {
    return await Set.FindAsync([id], ct);
  }

  public async Task<List<T>> GetAllAsync(CancellationToken ct = default) {
    return await Set.ToListAsync(ct);
  }

  public Task<int> CountAsync(Expression<Func<T, bool>>? criteria, CancellationToken ct = default) {
    return criteria == null ? Set.CountAsync(ct) : Set.CountAsync(criteria, ct);
  }

  public async Task<List<T>> GetByCriteriaAsync(
    Expression<Func<T, bool>> criteria,
    int page,
    int pageSize,
    CancellationToken ct = default
  ) {
    return await Set
      .Where(criteria)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(ct);
  }

  public async Task<T> AddAsync(T domain, CancellationToken ct = default) {
    try {
      await Set.AddAsync(domain, ct);
      await db.SaveChangesAsync(ct);
      return domain;
    } catch (DbUpdateException ex) {
      Console.WriteLine(ex);
      throw new DatabaseUpdateException($"Không thể thêm dữ liệu cho {typeof(T).Name}: {ex.Message}");
    }
  }

  public async Task UpdateAsync(T entity, CancellationToken ct = default) {
    try {
      Set.Update(entity);
      await db.SaveChangesAsync(ct);
    } catch (DbUpdateConcurrencyException ex) {
      Console.WriteLine(ex);
      throw new DatabaseUpdateException($"Xảy ra lỗi cập nhật dữ liệu {typeof(T).Name}");
    } catch (DbUpdateException ex) {
      Console.WriteLine(ex);
      throw new DatabaseUpdateException($"Không thể cập nhật dữ liệu {typeof(T).Name}");
    }
  }

  public async Task DeleteAsync(T entity, CancellationToken ct = default) {
    try {
      Set.Remove(entity);
      await db.SaveChangesAsync(ct);
    } catch (DbUpdateException ex) when (
      ex.InnerException?.Message.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase) == true
    ) {
      Console.WriteLine(ex);
      throw new DeleteNotAllowedException($"Không thể xóa {typeof(T).Name} vì đang được tham chiếu ở nơi khác.");
    } catch (DbUpdateException ex) {
      Console.WriteLine(ex);
      throw new DatabaseUpdateException($"Không thể xóa {typeof(T).Name}");
    }
  }
}