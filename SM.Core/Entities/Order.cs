using SM.Core.Enums;
using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Order(
  int customerId,
  int userId,
  decimal totalAmount,
  List<OrderItem> items,
  int? promoId = null,
  decimal discountAmount = 0
) : Base {
  public int CustomerId { get; private set; } = customerId;
  public int UserId { get; private set; } = userId;
  public int? PromoId { get; private set; } = promoId;
  public DateTime OrderDate { get; private set; } = DateTime.UtcNow;
  public OrderStatus Status { get; private set; } = OrderStatus.Pending;
  public decimal TotalAmount { get; } = totalAmount;
  public decimal DiscountAmount { get; private set; } = discountAmount;
  public List<OrderItem> OrderItems { get; private set; } = items;

  public void ApplyPromotion(int promoId, decimal discountAmount) {
    PromoId = promoId;
    DiscountAmount = TotalAmount < discountAmount ? TotalAmount : discountAmount;
  }

  public void RemovePromotion() {
    PromoId = null;
    DiscountAmount = 0;
  }

  public void Cancel() {
    if (Status != OrderStatus.Pending) {
      throw new InvalidStatusChangeException("Order is not in pending status");
    }

    Status = OrderStatus.Canceled;
  }

  public void Paid() {
    if (Status != OrderStatus.Pending) {
      throw new InvalidStatusChangeException("Order is not in pending status");
    }

    Status = OrderStatus.Paid;
  }
}