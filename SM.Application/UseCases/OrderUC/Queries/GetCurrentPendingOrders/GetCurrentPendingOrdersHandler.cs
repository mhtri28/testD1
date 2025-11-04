using MediatR;
using SM.Application.Mapper;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Queries.GetCurrentPendingOrders;

public class GetCurrentPendingOrdersHandler(IOrderRepository orderRepository)
  : IRequestHandler<GetCurrentPendingOrdersQuery, GetCurrentPendingOrdersResult>
{
    public async Task<GetCurrentPendingOrdersResult> Handle(GetCurrentPendingOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetTodayPendingAsync(cancellationToken);
        var mapper = new OrderMapper();
        var orderDtos = orders.Select(o => mapper.ToDto(o)).ToList();
        return new GetCurrentPendingOrdersResult { Orders = orderDtos };
    }
}


