using SM.Core.Enums;
using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Order(
  Guid customerId,
  Guid userId,
  Guid? promoId = null,
  decimal discountAmount = 0
) : Base {
  public Guid CustomerId { get; private set; } = customerId;
  public Guid UserId { get; private set; } = userId;
  public Guid? PromoId { get; private set; } = promoId;
  public DateTime OrderDate { get; private set; } = DateTime.Now;
  public OrderStatus Status { get; private set; } = OrderStatus.Pending;
  public decimal TotalPrice => Items.Sum(i => i.Subtotal);
  public decimal DiscountAmount { get; private set; } = discountAmount;
  public decimal TotalAmount => TotalPrice - DiscountAmount;
  public List<OrderItem> Items { get; } = [];
  public List<Payment> Payments { get; } = [];

  // Navigation properties
  public Customer? Customer { get; private set; }
  public User? User { get; private set; }
  public Promotion? Promotion { get; private set; }

  public void SetOrderDate(DateTime date) {
    OrderDate = date;
  }

  public void ApplyPromotion(Guid promoId, decimal discountAmount) {
    PromoId = promoId;
    DiscountAmount = TotalAmount < discountAmount ? TotalAmount : discountAmount;
  }

  public void RemovePromotion() {
    PromoId = null;
    DiscountAmount = 0;
  }

  public void AddItem(Guid productId, int quantity, decimal price) {
    var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
    if (existingItem != null) {
      existingItem.UpdateQuantity(existingItem.Quantity + quantity);
    } else {
      Items.Add(new OrderItem(Id, productId, quantity, price));
    }
  }

  public void RemoveItem(Guid productId) {
    var existingItem = Items.FirstOrDefault(i => i.ProductId == productId);
    if (existingItem != null) {
      Items.Remove(existingItem);
    }
  }

  public void SetItems(List<OrderItem> orderItems) {
    if (Items.Count > 0) {
      throw new InvalidOperationException("OrderUC items cannot be set when order already has items");
    }

    Items.AddRange(orderItems);
  }

  public void Cancel() {
    if (Status != OrderStatus.Pending) {
      throw new InvalidStatusChangeException("OrderUC is not in pending status");
    }

    Status = OrderStatus.Canceled;
  }

  public void Paid() {
    if (Status != OrderStatus.Pending) {
      throw new InvalidStatusChangeException("OrderUC is not in pending status");
    }

    Status = OrderStatus.Paid;
  }
}