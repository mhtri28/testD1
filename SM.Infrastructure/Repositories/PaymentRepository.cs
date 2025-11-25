using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class PaymentRepository(AppDbContext db) : EfRepository<Payment>(db), IPaymentRepository {
  public async Task<Payment?> GetByOrderIdAsync(
    Guid orderId, PaymentMethod method,
    CancellationToken cancellationToken = default
  ) {
    return await Set
      .OrderBy(x => x.PaymentDate)
      .FirstOrDefaultAsync(
        x => x.OrderId == orderId &&
             x.PaymentMethod == method &&
             !new[] { PaymentStatus.Failed, PaymentStatus.Success }.Contains(x.Status),
        cancellationToken
      );
  }
}