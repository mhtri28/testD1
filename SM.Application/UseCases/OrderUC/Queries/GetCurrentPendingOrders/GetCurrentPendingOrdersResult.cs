using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Queries.GetCurrentPendingOrders;

public class GetCurrentPendingOrdersResult {
  public required List<OrderDto> Orders { get; init; }
}


