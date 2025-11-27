namespace SM.Core.Entities;

public class OrderItem(Guid orderId, Guid productId, int quantity, decimal price) : Base {
  public Guid OrderId { get; private set; } = orderId;
  public Guid ProductId { get; private set; } = productId;
  public int Quantity { get; private set; } = quantity;
  public decimal Price { get; } = price;
  public decimal Subtotal => Price * Quantity;
  
  // Navigation property
  public Product? Product { get; private set; }

  public void UpdateQuantity(int quantity) {
    Quantity = quantity;
  }
}