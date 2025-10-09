using MediatR;

namespace SM.Application.UseCases.OrderUC.Commands.CancelOrder;

public record CancelOrderCommand : IRequest<CancelOrderResult> {
  public Guid OrderId { get; init; }
}
