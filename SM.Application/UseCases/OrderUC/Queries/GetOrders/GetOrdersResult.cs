using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrders;

public record GetOrdersResult
{
  public required List<OrderDto> Orders { get; init; }
  public required int Total { get; init; }
  public required string Message { get; init; }
}
