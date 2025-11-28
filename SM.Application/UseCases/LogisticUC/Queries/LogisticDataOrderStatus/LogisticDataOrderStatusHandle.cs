using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrderStatus
{
    public class LogisticDataOrderStatusHandle : IRequestHandler<LogisticDataOrderStatusQueries, List<LogisticDataOrderStatusResult>>
    {
        private readonly IOrderRepository _orderRepository;

        public LogisticDataOrderStatusHandle(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<List<LogisticDataOrderStatusResult>> Handle(LogisticDataOrderStatusQueries request, CancellationToken cancellationToken)
        {
            var orderByMonthCurrent = await _orderRepository.GetOrderByMonthAndYear(request.month, request.year, cancellationToken);

            var grouped = orderByMonthCurrent
                        .GroupBy(c => c.Status)
                        .ToDictionary(g => g.Key, g => g.Count());

            var orderedNames = new[] { "Paid", "Pending", "Cancelled" };
            var items = new List<LogisticDataOrderStatusResult>();
            foreach (var name in orderedNames)
            {
                int value = name switch
                {
                    "Paid" => grouped.TryGetValue(OrderStatus.Paid, out var v1) ? v1 : 0,
                    "Pending" => grouped.TryGetValue(OrderStatus.Pending, out var v2) ? v2 : 0,
                    "Cancelled" => grouped.TryGetValue(OrderStatus.Canceled, out var v3) ? v3 : 0,
                    _ => 0
                };
                items.Add(new LogisticDataOrderStatusResult(name, value));
            }

            return items;
        }
    }
}


