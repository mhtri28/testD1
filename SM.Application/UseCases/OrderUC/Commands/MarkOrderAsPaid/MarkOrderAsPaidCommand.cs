using MediatR;

namespace SM.Application.UseCases.OrderUC.Commands.MarkOrderAsPaid;

public record MarkOrderAsPaidCommand : IRequest<MarkOrderAsPaidResult> {
  public Guid OrderId { get; init; }
}
