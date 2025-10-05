using SM.Core.Entities;
using SM.Core.Enums;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class PromotionSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var promotionSet = dbContext.Set<Promotion>();

    var data = new (
      string Code, string? Desc, DiscountType Type, decimal Value,
      DateTime Start, DateTime End, decimal MinAmount, int Limit)[] {
        ("SALE10", "Giảm 10% cho mọi đơn hàng", DiscountType.Percent, 10,
          new DateTime(2025, 1, 1), new DateTime(2025, 12, 31), 0, 0),
        ("FREESHIP50K", "Giảm 50,000 cho đơn từ 300,000 trở lên", DiscountType.Fixed, 50000,
          new DateTime(2025, 3, 1), new DateTime(2025, 12, 31), 300000, 500),
        ("NEWUSER", "Giảm 20% cho khách hàng mới", DiscountType.Percent, 20,
          new DateTime(2025, 1, 1), new DateTime(2025, 6, 30), 0, 1),
        ("SUMMER15", "Giảm 15% mùa hè", DiscountType.Percent, 15,
          new DateTime(2025, 6, 1), new DateTime(2025, 8, 31), 50000, 1000),
        ("VIP100K", "Giảm 100,000 cho đơn từ 1 triệu", DiscountType.Fixed, 100000,
          new DateTime(2025, 1, 1), new DateTime(2025, 12, 31), 1000000, 200)
      };

    var promotions = data.Select(p =>
      new Promotion(p.Code, p.Desc, p.Type, p.Value, p.Start, p.End, p.MinAmount, p.Limit)
    ).ToList();

    await promotionSet.AddRangeAsync(promotions);
    await dbContext.SaveChangesAsync();
  }
}