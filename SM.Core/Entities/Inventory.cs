using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Inventory(int productId, int quantity) : Base {
  public int ProductId { get; private set; } = productId;
  public int Quantity { get; private set; } = quantity;
  public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

  public void IncreaseQuantity(int quantity) {
    Quantity += quantity;
  }

  public void DecreaseQuantity(int quantity) {
    if (Quantity < quantity) {
      throw new OutOfStockException("Insufficient quantity");
    }

    Quantity -= quantity;
  }

  public void UpdateQuantity(int quantity) {
    Quantity = quantity;
  }
}