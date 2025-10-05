using SM.API.Extensions.Controller;
using SM.API.Extensions.HttpContext;
using SM.API.Extensions.PaymentProvider;
using SM.API.Extensions.Swagger;

namespace SM.API.Extensions;

public static class ExtensionInjection {
  public static IServiceCollection AddExtension(this IServiceCollection services, IConfiguration config) {
    services
      .AddHttpContext(config)
      .AddPayment()
      .AddSwagger()
      .AddController();
    return services;
  }
}