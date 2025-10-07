using System.Linq.Expressions;
using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IRepository<T> where T : Base {
  Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
  Task<List<T>> GetAllAsync(CancellationToken ct = default);

  Task<int> CountAsync(Expression<Func<T, bool>>? criteria, CancellationToken ct = default);

  Task<List<T>> GetByCriteriaAsync(
    Expression<Func<T, bool>> criteria,
    int pageNumber = 1,
    int pageSize = 20,
    CancellationToken ct = default
  );

  Task<T> AddAsync(T entity, CancellationToken ct = default);
  Task UpdateAsync(T entity, CancellationToken ct = default);
  Task DeleteAsync(T entity, CancellationToken ct = default);
}