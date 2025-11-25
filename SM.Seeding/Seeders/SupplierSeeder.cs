using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class SupplierSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var supplierSet = dbContext.Set<Supplier>();

    var suppliers = new List<Supplier> {
      new("Công ty ABC", "0909123456", "abc@gmail.com", "Hà Nội"),
      new("Công ty XYZ", "0912123456", "xyz@gmail.com", "TP HCM"),
      new("Công ty 123", "0933123456", "123@gmail.com", "Đà Nẵng")
    };

    for (var i = 1; i <= suppliers.Count; i++) {
      suppliers[i - 1].SetId(Utils.IntStringToGuid(i.ToString()));
    }

    await supplierSet.AddRangeAsync(suppliers);
    await dbContext.SaveChangesAsync();
  }
}