using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Commands.CreateOrder;

public record CreateOrderResult {
  public required OrderDto Order { get; init; }
}
