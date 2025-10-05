using System.Linq.Expressions;
using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IRepository<T> where T : Base {
  Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
  Task<List<T>> GetAllAsync(CancellationToken ct = default);
  Task<List<T>> GetByCriteriaAsync(Expression<Func<T, bool>> criteria, CancellationToken ct = default);
  Task<T> AddAsync(T entity, CancellationToken ct = default);
  Task UpdateAsync(T entity, CancellationToken ct = default);
  Task DeleteAsync(T entity, CancellationToken ct = default);
}