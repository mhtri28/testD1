using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class CustomerSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var customerSet = dbContext.Set<Customer>();
    var customers = Enumerable.Range(1, 20)
      .Select(i => new Customer(
        $"Khách hàng {i}",
        $"09090000{i:D2}",
        $"kh{i}@mail.com",
        $"Địa chỉ {i}"
      ))
      .ToList();

    await customerSet.AddRangeAsync(customers);
    await dbContext.SaveChangesAsync();
  }
}