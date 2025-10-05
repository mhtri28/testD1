using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class CategoryRepository(AppDbContext db) : EfRepository<Category>(db), ICategoryRepository {
}