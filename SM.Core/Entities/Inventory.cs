using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Inventory(Guid productId, int quantity) : Base {
  public Guid ProductId { get; private set; } = productId;
  public int Quantity { get; private set; } = quantity;
  public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

  public void IncreaseQuantity(int quantity) {
    Quantity += quantity;
    UpdatedAt = DateTime.UtcNow;
  }

  public void DecreaseQuantity(int quantity) {
    if (Quantity < quantity) {
      throw new OutOfStockException("Insufficient quantity");
    }

    Quantity -= quantity;
    UpdatedAt = DateTime.UtcNow;
  }

  public void UpdateQuantity(int quantity) {
    Quantity = quantity;
    UpdatedAt = DateTime.UtcNow;
  }
}