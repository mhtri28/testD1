using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;
using System.Globalization;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenueNMonth
{
    public class LogisticDataRevenueNMonthHandle : IRequestHandler<LogisticDataRevenueNMonthQueries, LogisticDataRevenueNMonthResult>
    {
        private readonly IOrderRepository _orderRepository;

        public LogisticDataRevenueNMonthHandle(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<LogisticDataRevenueNMonthResult> Handle(LogisticDataRevenueNMonthQueries request, CancellationToken cancellationToken)
        {
            int months = request.month <= 0 ? 1 : request.month;

            var data = new List<RevenueMonthData>(months);
            var now = DateTime.Now;

            for (int i = months - 1; i >= 0; i--)
            {
                var target = new DateTime(now.Year, now.Month, 1).AddMonths(-i);

                // NOTE: Repository filters by month only (no year). Good enough for now to match existing behavior.
                var orders = await _orderRepository.GetOrderByMonth(target.Month, cancellationToken);

                var revenue = orders
                    .Where(o => o.Status == OrderStatus.Paid)
                    .Sum(o => o.TotalAmount);

                string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(target.Month);
                data.Add(new RevenueMonthData(monthName, (int)Math.Round(revenue)));
            }

            return new LogisticDataRevenueNMonthResult(data);
        }
    }
}
