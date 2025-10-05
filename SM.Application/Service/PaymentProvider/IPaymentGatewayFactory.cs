using SM.Application.Enums;
using SM.Core.Enums;

namespace SM.Application.Service.PaymentProvider;

public interface IPaymentGatewayFactory {
  public IPaymentGateway Create(PaymentMethod paymentMethod);
}