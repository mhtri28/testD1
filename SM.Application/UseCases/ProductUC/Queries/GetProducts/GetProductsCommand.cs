using MediatR;

namespace SM.Application.UseCases.ProductUC.Queries.GetProducts;

public record GetProductsCommand : IRequest<GetProductsResult> {
  public string SearchTerm { get; init; } = string.Empty;
  public Guid? CategoryId { get; init; }
  public Guid? SupplierId { get; init; }
  public decimal? MinPrice { get; init; }
  public decimal? MaxPrice { get; init; }
  public string? Unit { get; init; }
  public int Page { get; init; } = 1;
  public int PageSize { get; init; } = 10;
}
