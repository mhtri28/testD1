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
      Guid? customerId = null,
      OrderStatus? status = null,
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
          .AsQueryable();

        // Filter by customerId
        if (customerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == customerId.Value);
        }

        // Filter by status
        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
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