using SM.Core.Common;

namespace SM.Core.Entities;

public class Product(
  Guid categoryId,
  Guid supplierId,
  string url,
  string productName,
  decimal price,
  string unit = "pcs",
  string? barcode = null
) : Base {
  public Guid CategoryId { get; private set; } = categoryId;
  public Guid SupplierId { get; private set; } = supplierId;
  public string ProductName { get; private set; } = productName;
  public string Url { get; private set; } = url;
  public string? Barcode { get; private set; } = barcode;
  public decimal Price { get; private set; } = price;
  public string Unit { get; private set; } = unit;
  public DateTime CreatedAt { get; private set; } = TimeHelper.Now;

  public void Update(string? productName, string? url, decimal? price, string? unit, string? barcode) {
    ProductName = productName ?? ProductName;
    Url = url ?? Url;
    Price = price ?? Price;
    Unit = unit ?? Unit;
    Barcode = barcode ?? Barcode;
  }

  public void UpdateCategory(Guid categoryId) {
    CategoryId = categoryId;
  }

  public void UpdateSupplier(Guid supplierId) {
    SupplierId = supplierId;
  }
}