using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IInventoryRepository : IRepository<Inventory> {
  Task<Inventory?> GetByProductIdAsync(Guid productId, CancellationToken ct = default);
}