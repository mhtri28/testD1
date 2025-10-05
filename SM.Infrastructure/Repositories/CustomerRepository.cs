using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : EfRepository<Customer>(db), ICustomerRepository {
}