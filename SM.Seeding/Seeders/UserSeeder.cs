using SM.Core.Entities;
using SM.Core.Enums;
using SM.Infrastructure.Adapters.Security;
using SM.Infrastructure.Database;
using SM.Seeding.Common;

namespace SM.Seeding.Seeders;

public class UserSeeder(AppDbContext dbContext) : IDbSeeder {
  public async Task SeedAsync() {
    var userSet = dbContext.Set<User>();
    var passwordHasher = new PasswordHasher();


    var users = new List<User> {
      new("admin", passwordHasher.HashPassword("123456"), "Quản trị viên", Role.Admin),
      new("staff01", passwordHasher.HashPassword("123456"), "Nguyễn Văn A"),
      new("staff02", passwordHasher.HashPassword("123456"), "Lê Thị B")
    };

    await userSet.AddRangeAsync(users);
    await dbContext.SaveChangesAsync();
  }
}