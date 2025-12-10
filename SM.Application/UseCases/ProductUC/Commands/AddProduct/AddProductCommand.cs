using MediatR;

namespace SM.Application.UseCases.ProductUC.Commands.AddProduct;

public record AddProductCommand : IRequest<AddProductResult> {
  public Guid CategoryId { get; init; }
  public Guid SupplierId { get; init; }
  public string ProductName { get; init; } = string.Empty;
  public string? Url { get; init; } = string.Empty;
  public decimal Price { get; init; }
  public string Unit { get; init; } = "pcs";
  public string Barcode { get; init; } = string.Empty;
  public int Quantity { get; init; } = 0;
}