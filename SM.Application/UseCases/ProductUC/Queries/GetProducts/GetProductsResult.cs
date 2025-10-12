using SM.Application.DTOs;

namespace SM.Application.UseCases.ProductUC.Queries.GetProducts;

public record GetProductsResult {
  public List<ProductDto> Products { get; init; } = [];
  public int Total { get; init; }
}
