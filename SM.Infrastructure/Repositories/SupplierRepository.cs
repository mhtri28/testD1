using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class SupplierRepository(AppDbContext db) : EfRepository<Supplier>(db), ISupplierRepository {
}