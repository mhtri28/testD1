using MediatR;

namespace SM.Application.UseCases.ProductUC.Commands.RemoveProduct;

public record RemoveProductCommand : IRequest<Unit> {
  public Guid Id { get; init; }
}
