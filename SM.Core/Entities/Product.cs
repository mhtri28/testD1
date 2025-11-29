namespace SM.Core.Entities;

public class Product(
  Guid categoryId,
  Guid supplierId,
  string url,
  string productName,
  decimal price,
  string unit = "pcs",
  string? barcode = null,
  int quantity = 0
) : Base {
  public Guid CategoryId { get; private set; } = categoryId;
  public Guid SupplierId { get; private set; } = supplierId;
  public string ProductName { get; private set; } = productName;
  public string Url { get; private set; } = url;
  public string? Barcode { get; private set; } = barcode;
  public decimal Price { get; private set; } = price;
  public string Unit { get; private set; } = unit;
  public int Quantity { get; private set; } = quantity;
  public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

  public void Update(string? productName, string? url, decimal? price, string? unit, string? barcode, int? quantity = null) {
    ProductName = productName ?? ProductName;
    Url = url ?? Url;
    Price = price ?? Price;
    Unit = unit ?? Unit;
    Barcode = barcode ?? Barcode;
    if (quantity.HasValue) Quantity = quantity.Value;
  }

  public void UpdateQuantity(int quantity) {
    Quantity = quantity;
  }

  public void AddQuantity(int amount) {
    Quantity += amount;
  }

  public void ReduceQuantity(int amount) {
    if (Quantity < amount) {
      throw new InvalidOperationException("Số lượng tồn kho không đủ");
    }
    Quantity -= amount;
  }

  public void UpdateCategory(Guid categoryId) {
    CategoryId = categoryId;
  }

  public void UpdateSupplier(Guid supplierId) {
    SupplierId = supplierId;
  }
}