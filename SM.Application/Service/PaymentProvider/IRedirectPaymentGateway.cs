using SM.Core.Entities;
using SM.Core.Enums;
using SM.Application.Enums;

namespace SM.Application.Service.PaymentProvider;

public interface IRedirectPaymentGateway : IPaymentGateway {
  PaymentGatewayType IPaymentGateway.GatewayType() => PaymentGatewayType.Redirect;
  string GetRedirectUrl(Payment payment);
  PaymentStatus VerifyRedirect(Dictionary<string, string> callbackParams);
}