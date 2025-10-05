using SM.Application.Service.PaymentProvider;
using SM.Core.Enums;

namespace SM.API.Extensions.PaymentProvider.Implements;

public class PaymentGatewayFactory : IPaymentGatewayFactory {
  public IPaymentGateway Create(PaymentMethod paymentMethod) {
    throw new NotImplementedException();
  }
}