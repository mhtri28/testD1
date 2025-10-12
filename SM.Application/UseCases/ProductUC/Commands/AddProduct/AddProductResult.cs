using SM.Application.DTOs;

namespace SM.Application.UseCases.ProductUC.Commands.AddProduct;

public record AddProductResult {
  public required ProductDto Product { get; init; }
}
