using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : EfRepository<Order>(db), IOrderRepository
{
  // Override GetByIdAsync to include Items
  public new async Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default)
  {
    return await Set
      .Include(o => o.Items)
        .ThenInclude(i => i.Product)
      .Include(o => o.Customer)
      .Include(o => o.Promotion)
      .FirstOrDefaultAsync(o => o.Id == id, ct);
  }

  public async Task<(List<Order> Orders, int Total)> GetListAsync(
    int page,
    int pageSize,
    string? customerName = null,
    OrderStatus? status = null,
    PaymentMethod? paymentMethod = null,
    DateTime? fromDate = null,
    DateTime? toDate = null,
    CancellationToken ct = default
  )
  {
    var query = Set
      .Include(o => o.Items)
        .ThenInclude(i => i.Product)
      .Include(o => o.Customer)
      .Include(o => o.Promotion)
      .Include(o => o.Payments)
      .AsQueryable();

    // Filter by customerName
    if (!string.IsNullOrWhiteSpace(customerName))
    {
      query = query.Where(o => o.Customer != null && EF.Functions.Like(o.Customer.Name, $"%{customerName}%"));
    }

    // Filter by status
    if (status.HasValue)
    {
      query = query.Where(o => o.Status == status.Value);
    }

    // Filter by payment method
    if (paymentMethod.HasValue)
    {
      query = query.Where(o => o.Payments.Any(p => p.PaymentMethod == paymentMethod.Value));
    }

    // Filter by date range
    if (fromDate.HasValue)
    {
      query = query.Where(o => o.OrderDate >= fromDate.Value);
    }

    if (toDate.HasValue)
    {
      query = query.Where(o => o.OrderDate <= toDate.Value);
    }

    // Get total count
    var total = await query.CountAsync(ct);

    // Apply pagination and order by date desc
    var orders = await query
      .OrderByDescending(o => o.OrderDate)
      .Skip((page - 1) * pageSize)
      .Take(pageSize)
      .ToListAsync(ct);

    return (orders, total);
  }

  public async Task<List<Order>> GetOrderByMonthAndYear(int month, int year, CancellationToken cancellationToken)
  {
    return await Set
        .Include(o => o.Items)
        .Where(o => o.OrderDate.Month == month && o.OrderDate.Year == year)
        .ToListAsync(cancellationToken);
  }

  public async Task<List<Order>> GetOrderByMonth(int month, CancellationToken cancellationToken)
  {
    return await Set
        .Include(o => o.Items)
        .Where(o => o.OrderDate.Month == month)
        .ToListAsync(cancellationToken);
  }

  public async Task<List<Order>> GetTodayPendingAsync(CancellationToken ct = default)
  {
    var utcStart = DateTime.UtcNow.Date;
    var utcEnd = utcStart.AddDays(1);

    return await Set
        .Include(o => o.Items)
            .ThenInclude(i => i.Product)
        .Include(o => o.Customer)
        .Include(o => o.Promotion)
        .Where(o => o.Status == OrderStatus.Pending
                    && o.OrderDate >= utcStart
                    && o.OrderDate < utcEnd)
        .OrderByDescending(o => o.OrderDate)
        .ToListAsync(ct);
  }
}