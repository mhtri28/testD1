using SM.Application.DTOs;

namespace SM.Application.UseCases.ProductUC.Queries.GetProduct;

public record GetProductResult {
  public required ProductDto Product { get; init; }
}
