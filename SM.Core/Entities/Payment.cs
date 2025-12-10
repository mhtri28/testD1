using SM.Core.Common;
using SM.Core.Enums;
using SM.Core.Exceptions;

namespace SM.Core.Entities;

public class Payment : Base {
  public Payment(Guid orderId, decimal amount, PaymentMethod method, string? url = null) {
    OrderId = orderId;
    Amount = amount;
    PaymentMethod = method;
    Status = PaymentStatus.Pending;
    PaymentDate = DateTime.Now;
    Url = url;
  }

  private Payment() {
  }

  public Guid OrderId { get; private set; }
  public Order? Order { get; private set; }
  public decimal Amount { get; private set; }
  public PaymentMethod PaymentMethod { get; private set; }
  public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;
  public DateTime PaymentDate { get; private set; } = TimeHelper.Now;
  public string? Url { get; private set; }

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