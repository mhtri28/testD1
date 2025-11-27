using SM.Core.Enums;

namespace SM.Application.Service.Payment;

public interface IGatewayFactory {
  public IGateway Create(PaymentMethod method);
}