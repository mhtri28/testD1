using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class InventorySeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var inventorySet = dbContext.Set<Inventory>();
    var products = await dbContext.Set<Product>().ToListAsync();

    var rand = new Random();
    var inventories = products.Select(p =>
      new Inventory(p.Id, rand.Next(20, 201))
    ).ToList();

    await inventorySet.AddRangeAsync(inventories);
    await dbContext.SaveChangesAsync();
  }
}