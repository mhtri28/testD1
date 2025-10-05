using SM.API.Extensions.PaymentProvider.Implements;
using SM.Application.Service.PaymentProvider;

namespace SM.API.Extensions.PaymentProvider;

public static class PaymentInjection {
  public static IServiceCollection AddPayment(this IServiceCollection services) {
    services.AddScoped<IPaymentGatewayFactory, PaymentGatewayFactory>();
    return services;
  }
}