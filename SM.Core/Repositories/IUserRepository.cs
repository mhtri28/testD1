using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IUserRepository : IRepository<User>
{

    Task<User?> GetByUsernameAsync(string username);
}