using SM.Core.Enums;
using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Payment(Guid orderId, decimal amount, PaymentMethod paymentMethod = PaymentMethod.Cash) : Base {
  public Guid OrderId { get; private set; } = orderId;
  public decimal Amount { get; private set; } = amount;
  public PaymentMethod PaymentMethod { get; private set; } = paymentMethod;
  public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
  public DateTime PaymentDate { get; private set; } = DateTime.UtcNow;

  public void MarkSuccess() {
    if (Status != PaymentStatus.Pending) {
      throw new InvalidStatusChangeException("PaymentUC is not in pending status");
    }

    Status = PaymentStatus.Success;
  }

  public void MarkFailed() {
    if (Status != PaymentStatus.Pending) {
      throw new InvalidStatusChangeException("PaymentUC is not in pending status");
    }

    Status = PaymentStatus.Failed;
  }

  public void MarkPending() {
    if (Status != PaymentStatus.Failed) {
      throw new InvalidStatusChangeException("PaymentUC is not in failed status");
    }

    Status = PaymentStatus.Pending;
  }
}