namespace SM.Core.Entities;

public class OrderItem(int orderId, int productId, int quantity, decimal price) : Base {
  public int OrderId { get; private set; } = orderId;
  public int ProductId { get; private set; } = productId;
  public int Quantity { get; private set; } = quantity;
  public decimal Price { get; private set; } = price;
  public decimal Subtotal { get; private set; } = price * quantity;
}