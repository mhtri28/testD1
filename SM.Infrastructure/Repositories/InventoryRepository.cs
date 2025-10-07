using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class InventoryRepository(AppDbContext db) : EfRepository<Inventory>(db), IInventoryRepository {
  public async Task<Inventory?> GetByProductIdAsync(Guid productId) {
    return await Set.FirstOrDefaultAsync(x => x.ProductId == productId);
  }
}