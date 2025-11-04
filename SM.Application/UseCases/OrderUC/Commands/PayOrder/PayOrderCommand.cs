using MediatR;
using SM.Core.Enums;

namespace SM.Application.UseCases.OrderUC.Commands.PayOrder;

public record PayOrderCommand : IRequest<PayOrderResult> {
  public PaymentMethod Method;
  public Guid OrderId;
}