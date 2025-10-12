using MediatR;

namespace SM.Application.UseCases.ProductUC.Commands.UpdateProduct;

public record UpdateProductCommand : IRequest<Unit> {
  public Guid Id { get; init; }
  public Guid CategoryId { get; init; }
  public Guid SupplierId { get; init; }
  public string ProductName { get; init; } = string.Empty;
  public decimal Price { get; init; }
  public string Unit { get; init; } = "pcs";
  public string? Barcode { get; init; }
}
