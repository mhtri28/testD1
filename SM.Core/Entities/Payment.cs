using SM.Core.Enums;
using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Payment(int orderId, decimal amount, PaymentMethod method = PaymentMethod.Cash) : Base {
  public int OrderId { get; private set; } = orderId;
  public decimal Amount { get; private set; } = amount;
  public PaymentMethod PaymentMethod { get; private set; } = method;
  public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
  public DateTime PaymentDate { get; private set; } = DateTime.UtcNow;

  public void MarkSuccess() {
    if (Status != PaymentStatus.Pending) {
      throw new InvalidStatusChangeException("Payment is not in pending status");
    }

    Status = PaymentStatus.Success;
  }

  public void MarkFailed() {
    if (Status != PaymentStatus.Pending) {
      throw new InvalidStatusChangeException("Payment is not in pending status");
    }

    Status = PaymentStatus.Failed;
  }

  public void MarkPending() {
    if (Status != PaymentStatus.Failed) {
      throw new InvalidStatusChangeException("Payment is not in failed status");
    }

    Status = PaymentStatus.Pending;
  }
}