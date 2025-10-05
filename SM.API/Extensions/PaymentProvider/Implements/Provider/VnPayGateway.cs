using SM.Application.Service.PaymentProvider;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.API.Extensions.PaymentProvider.Implements.Provider;

public class VnPayGateway : IRedirectPaymentGateway {
  public string GetRedirectUrl(Payment payment) {
    throw new NotImplementedException();
  }

  public PaymentStatus VerifyRedirect(Dictionary<string, string> callbackParams) {
    throw new NotImplementedException();
  }
}