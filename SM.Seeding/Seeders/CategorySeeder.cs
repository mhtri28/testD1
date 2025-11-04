using SM.Core.Entities;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class CategorySeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var categorySet = dbContext.Set<Category>();

    var categories = new List<Category> {
      new("Đồ uống"),
      new("Bánh kẹo"),
      new("Gia vị"),
      new("Đồ gia dụng"),
      new("Mỹ phẩm")
    };

    for (var i = 1; i <= categories.Count; i++) {
      categories[i - 1].SetId(Utils.IntStringToGuid(i.ToString()));
    }

    await categorySet.AddRangeAsync(categories);
    await dbContext.SaveChangesAsync();
  }
}