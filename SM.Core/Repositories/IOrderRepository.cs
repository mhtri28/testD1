using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Core.Repositories;

public interface IOrderRepository : IRepository<Order>
{
  Task<(List<Order> Orders, int Total)> GetListAsync(
    int page,
    int pageSize,
    string? customerName = null,
    OrderStatus? status = null,
    PaymentMethod? paymentMethod = null,
    DateTime? fromDate = null,
    DateTime? toDate = null,
    CancellationToken ct = default
  );

  Task<List<Order>> GetOrderByMonthAndYear(int month, int year, CancellationToken cancellationToken);
  Task<List<Order>> GetOrderByMonth(int month, CancellationToken cancellationToken);

  Task<List<Order>> GetTodayPendingAsync(CancellationToken ct = default);
}