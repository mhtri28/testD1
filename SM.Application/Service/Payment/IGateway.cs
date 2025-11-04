using SM.Core.Enums;

namespace SM.Application.Service.Payment;

public interface IGateway {
  string GetPaymentUrl(decimal amount, Guid paymentId, Guid orderId);
  bool VerifyPaymentCallback(Dictionary<string, string> callbackParams);

  (Guid paymentId, Guid orderId, PaymentStatus paymentStatus) GetPaymentCallback(
    Dictionary<string, string> callbackParams);
}