using MediatR;

namespace SM.Application.UseCases.ProductUC.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<Unit> {
  public Guid Id { get; init; }
  public Guid CategoryId { get; init; }
  public Guid SupplierId { get; init; }
  public string? ProductName { get; init; }
  public string? Url { get; init; }
  public decimal? Price { get; init; }
  public string? Unit { get; init; }
  public string? Barcode { get; init; }
  public int? Quantity { get; init; }
}