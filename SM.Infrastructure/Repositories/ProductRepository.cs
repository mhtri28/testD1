using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : EfRepository<Product>(db), IProductRepository {
}