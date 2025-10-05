using SM.Core.Entities;
using SM.Core.Enums;
using SM.Application.Enums;

namespace SM.Application.Service.PaymentProvider;

public interface ISessionPaymentGateway : IPaymentGateway {
  PaymentGatewayType IPaymentGateway.GatewayType() => PaymentGatewayType.Session;
  string CreateSession(Payment payment);
  PaymentStatus VerifySession(string sessionId);
}