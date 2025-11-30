using MediatR;
using SM.Application.Mapper;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrders;

public class GetOrdersHandler(IOrderRepository orderRepository)
  : IRequestHandler<GetOrdersCommand, GetOrdersResult>
{
  public async Task<GetOrdersResult> Handle(GetOrdersCommand cmd, CancellationToken ct)
  {
    // Parse status string to enum
    OrderStatus? status = null;
    if (!string.IsNullOrWhiteSpace(cmd.Status))
    {
      if (Enum.TryParse<OrderStatus>(cmd.Status, true, out var parsedStatus))
      {
        status = parsedStatus;
      }
    }

    // Parse payment method string to enum
    PaymentMethod? paymentMethod = null;
    if (!string.IsNullOrWhiteSpace(cmd.PaymentMethod))
    {
      if (Enum.TryParse<PaymentMethod>(cmd.PaymentMethod, true, out var parsedMethod))
      {
        paymentMethod = parsedMethod;
      }
    }

    // Get orders from repository
    var (orders, total) = await orderRepository.GetListAsync(
      cmd.Page,
      cmd.PageSize,
      cmd.CustomerName,
      status,
      paymentMethod,
      cmd.FromDate,
      cmd.ToDate,
      ct
    );

    // Map to DTOs
    var mapper = new OrderMapper();
    var orderDtos = orders.Select(o => mapper.ToDto(o)).ToList();

    var message = total > 0 ? "Lấy danh sách đơn hàng thành công" : "Không tìm thấy đơn hàng nào phù hợp với tiêu chí tìm kiếm";

    return new GetOrdersResult
    {
      Orders = orderDtos,
      Total = total,
      Message = message
    };
  }
}
