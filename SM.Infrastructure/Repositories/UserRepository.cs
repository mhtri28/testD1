using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : EfRepository<User>(db), IUserRepository
{

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await Set.FirstOrDefaultAsync(x => x.Username == username);
    }
}