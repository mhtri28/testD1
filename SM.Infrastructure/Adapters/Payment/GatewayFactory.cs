using Microsoft.Extensions.Options;
using SM.Application.Service.Payment;
using SM.Core.Enums;
using SM.Infrastructure.Adapters.Payment.Config;
using SM.Infrastructure.Adapters.Payment.Gateways;

namespace SM.Infrastructure.Adapters.Payment;

public class GatewayFactory(IOptions<VnPayProperties> vnPayOptions) : IGatewayFactory {
  private readonly VnPayProperties _vnPayProperties = vnPayOptions.Value;

  public IGateway Create(PaymentMethod method) {
    Dictionary<PaymentMethod, IGateway> gateways =
      new() {
        { PaymentMethod.BankTransfer, new VnPayGateway(_vnPayProperties) },
      };
    return gateways[method];
  }
}