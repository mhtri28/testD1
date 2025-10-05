using SM.Application.Enums;

namespace SM.Application.Service.PaymentProvider;

public interface IPaymentGateway {
  PaymentGatewayType GatewayType();
}