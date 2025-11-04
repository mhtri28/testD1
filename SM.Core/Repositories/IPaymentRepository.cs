using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Core.Repositories;

public interface IPaymentRepository : IRepository<Payment> {
  Task<Payment?> GetByOrderIdAsync(Guid orderId, PaymentMethod method, CancellationToken cancellationToken = default);
}