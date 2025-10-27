using MediatR;

namespace SM.Application.UseCases.ProductUC.Queries.GetProduct;

public record GetProductCommand : IRequest<GetProductResult> {
  public Guid Id { get; init; }
}
