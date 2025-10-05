namespace SM.Application.DTOs;

public class ProductDto : Dto {
  public int Id { get; init; }
  public int CategoryId { get; init; }
  public int SupplierId { get; init; }
  public string ProductName { get; init; } = "";
  public string? Barcode { get; init; }
  public decimal Price { get; init; }
  public string Unit { get; init; } = "pcs";
  public DateTime CreatedAt { get; init; }
}