namespace SM.Application.DTOs;

public class ProductDto : Dto {
  public Guid CategoryId { get; init; }
  public Guid SupplierId { get; init; }
  public string ProductName { get; init; } = "";
  public string Url { get; set; } = "";
  public string? Barcode { get; init; }
  public decimal Price { get; init; }
  public string Unit { get; init; } = "pcs";
  public int Quantity { get; init; }
  public DateTime CreatedAt { get; init; }
}