using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrder
{
    public class LogisticDataOrderHandle : IRequestHandler<LogisticDataOrderQueries, LogisticDataOrderResult>
    {
        IOrderRepository _orderRepository;
        ICustomerRepository _customerRepository;

        public LogisticDataOrderHandle(IOrderRepository orderRepository, ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }


        public async Task<LogisticDataOrderResult> Handle(LogisticDataOrderQueries request, CancellationToken cancellationToken)
        {
            var orderByMonthCurrent = await _orderRepository.GetOrderByMonth(DateTime.Now.Month, cancellationToken);

            var countOrderInMonthCurrent = orderByMonthCurrent
                                                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                                                        .Count();

            DateTime now = DateTime.Now;
            DateTime beforeOneMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
            var orderByMonthBefore = await _orderRepository.GetOrderByMonth(beforeOneMonth.Month, cancellationToken);
            var countOrderInMonthBefore = orderByMonthBefore
                                            .Where(c => c.Status.Equals(OrderStatus.Paid))
                                            .Count();



            double changePercent = countOrderInMonthBefore > 0 ? (double)(countOrderInMonthCurrent - countOrderInMonthBefore) / countOrderInMonthBefore : 0;
            string changePercentString = (changePercent >= 0 ? "+" : "") + (changePercent * 100).ToString("F2") + "%";

            string changeType = changePercent > 0 ? "increase" : "decrease";


            var grouped = orderByMonthCurrent
                                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                                        .GroupBy(c => c.OrderDate.Day)
                                        .Select(g => new DetailDataLogistic($"Day {g.Key}", g.Count()))
                                        .ToList();
            var result = Enumerable.Range(1, DateTime.Now.Day)
                                    .Select(day =>
                                    {
                                        var existing = grouped.FirstOrDefault(x => x.Name == $"Day {day}");
                                        return existing ?? new DetailDataLogistic($"Day {day}", 0);
                                    })
                                    .ToList();

            return new LogisticDataOrderResult($"{countOrderInMonthCurrent}", changePercentString, changeType, result);
        }

    }
}
