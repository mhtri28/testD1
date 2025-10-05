using SM.Infrastructure.Database;
using SM.Seeding.Common;
using SM.Seeding.Seeders;

namespace SM.Seeding;

public class MasterSeeder(AppDbContext dbContext) {
  public async Task SeedAllAsync() {
    var seeders = new List<IDbSeeder> {
      new CategorySeeder(dbContext),
      new SupplierSeeder(dbContext),
      new ProductSeeder(dbContext),
      new InventorySeeder(dbContext),
      new CustomerSeeder(dbContext),
      new UserSeeder(dbContext),
      new PromotionSeeder(dbContext),
      new OrderSeeder(dbContext),
      new PaymentSeeder(dbContext)
    };

    foreach (var seeder in seeders) {
      await seeder.SeedAsync();
    }
  }
}