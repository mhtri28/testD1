using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface IPaymentRepository : IRepository<Payment> {
  Task<Payment?> GetByOrderIdAsync(Guid orderId);
}