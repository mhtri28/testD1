using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : EfRepository<Order>(db), IOrderRepository {
}