using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class PaymentRepository(AppDbContext db) : EfRepository<Payment>(db), IPaymentRepository {
  public async Task<Payment?> GetByOrderIdAsync(Guid orderId) {
    return await Set.FirstOrDefaultAsync(x => x.OrderId == orderId);
  }
}