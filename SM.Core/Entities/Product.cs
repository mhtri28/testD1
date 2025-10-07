namespace SM.Core.Entities;

public class Product(
  Guid categoryId,
  Guid supplierId,
  string productName,
  decimal price,
  string unit = "pcs",
  string? barcode = null
) : Base {
  public Guid CategoryId { get; private set; } = categoryId;
  public Guid SupplierId { get; private set; } = supplierId;
  public string ProductName { get; private set; } = productName;
  public string? Barcode { get; private set; } = barcode;
  public decimal Price { get; private set; } = price;
  public string Unit { get; private set; } = unit;
  public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

  public void Update(string productName, decimal price, string unit, string? barcode) {
    ProductName = productName;
    Price = price;
    Unit = unit;
    Barcode = barcode;
  }

  public void UpdateCategory(Guid categoryId) {
    CategoryId = categoryId;
  }

  public void UpdateSupplier(Guid supplierId) {
    SupplierId = supplierId;
  }
}