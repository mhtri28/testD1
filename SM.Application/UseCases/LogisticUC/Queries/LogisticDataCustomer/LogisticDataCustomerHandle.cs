using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer
{
    public class LogisticDataCustomerHandle : IRequestHandler<LogisticDataCustomerQueries, LogisticDataCustomerResult>
    {
        IOrderRepository _orderRepository;
        ICustomerRepository _customerRepository;

        public LogisticDataCustomerHandle(IOrderRepository orderRepository, ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }


        public async Task<LogisticDataCustomerResult> Handle(LogisticDataCustomerQueries request, CancellationToken cancellationToken)
        {
            var orderByMonthCurrent = await _orderRepository.GetOrderByMonth(DateTime.Now.Month, cancellationToken);

            var countCustomerInMonthCurrent = orderByMonthCurrent
                                            .Where(c => c.Status.Equals(OrderStatus.Paid))
                                            .Select(odm => odm.CustomerId)
                                            .Distinct()
                                            .Count();

            DateTime now = DateTime.Now;
            DateTime beforeOneMonth = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
            var orderByMonthBefore = await _orderRepository.GetOrderByMonth(beforeOneMonth.Month, cancellationToken);
            var countCustomerInMonthBefore = orderByMonthBefore
                                            .Where(c => c.Status.Equals(OrderStatus.Paid))
                                            .Select(odm => odm.CustomerId)
                                            .Distinct()
                                            .Count();

            float changePercent = countCustomerInMonthBefore > 0 ? (countCustomerInMonthCurrent - countCustomerInMonthBefore) / countCustomerInMonthBefore : 0;
            string changePercentString = changePercent > 0 ? "+" + changePercent * 100 + "%" : changePercent * 100 + "%";

            string changeType = changePercent > 0 ? "increase" : "decrease";


            var grouped = orderByMonthCurrent
                                        .Where(c => c.Status.Equals(OrderStatus.Paid))
                                        .GroupBy(c => c.OrderDate.Day)
                                        .Select(g => new DetailDataLogistic($"Day {g.Key}", g.DistinctBy(x => x.CustomerId).Count()))
                                        .ToList();
            var result = Enumerable.Range(1, DateTime.Now.Day)
                                    .Select(day =>
                                    {
                                        var existing = grouped.FirstOrDefault(x => x.Name == $"Day {day}");
                                        return existing ?? new DetailDataLogistic($"Day {day}", 0);
                                    })
                                    .ToList();

            return new LogisticDataCustomerResult($"{countCustomerInMonthCurrent}", changePercentString, changeType, result);
        }

    }
}
