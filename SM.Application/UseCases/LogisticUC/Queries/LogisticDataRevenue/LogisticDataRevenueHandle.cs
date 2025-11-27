using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenue
{
    public class LogisticDataRevenueHandle : IRequestHandler<LogisticDataRevenueQueries, LogisticDataRevenueResult>
    {
        private readonly IOrderRepository _orderRepository;

        public LogisticDataRevenueHandle(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<LogisticDataRevenueResult> Handle(LogisticDataRevenueQueries request, CancellationToken cancellationToken)
        {
            var orderByMonthCurrent = await _orderRepository.GetOrderByMonth(DateTime.Now.Month, cancellationToken);

            var revenueMonthCurrent = orderByMonthCurrent
                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                        .Sum(o => o.TotalAmount);

            DateTime now = DateTime.Now;
            DateTime beforeOneMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
            var orderByMonthBefore = await _orderRepository.GetOrderByMonth(beforeOneMonth.Month, cancellationToken);
            var revenueMonthBefore = orderByMonthBefore
                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                        .Sum(o => o.TotalAmount);

            float changePercent = revenueMonthBefore > 0 ? (float)((revenueMonthCurrent - revenueMonthBefore) / revenueMonthBefore) : 0;
            string changePercentString = (changePercent >= 0 ? "+" : "") + (changePercent * 100).ToString("F2") + "%";
            string changeType = changePercent > 0 ? "increase" : "decrease";

            var grouped = orderByMonthCurrent
                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                        .GroupBy(c => c.OrderDate.Day)
                        .Select(g => new DetailDataLogistic($"Day {g.Key}", (int)Math.Round(g.Sum(x => x.TotalAmount))))
                        .ToList();

            var detailData = Enumerable.Range(1, DateTime.Now.Day)
                        .Select(day =>
                        {
                            var existing = grouped.FirstOrDefault(x => x.Name == $"Day {day}");
                            return existing ?? new DetailDataLogistic($"Day {day}", 0);
                        })
                        .ToList();

            return new LogisticDataRevenueResult(revenueMonthCurrent.ToString("F2"), changePercentString, changeType, detailData);
        }
    }
}


