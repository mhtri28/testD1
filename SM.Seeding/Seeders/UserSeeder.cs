using SM.Core.Entities;
using SM.Core.Enums;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class UserSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var userSet = dbContext.Set<User>();

    var users = new List<User> {
      new("admin", "123456", "Quản trị viên", Role.Admin),
      new("staff01", "123456", "Nguyễn Văn A"),
      new("staff02", "123456", "Lê Thị B")
    };

    await userSet.AddRangeAsync(users);
    await dbContext.SaveChangesAsync();
  }
}