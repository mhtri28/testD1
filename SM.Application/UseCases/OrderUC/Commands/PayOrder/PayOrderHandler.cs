using MediatR;
using SM.Application.Exceptions;
using SM.Application.Service.Payment;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.PayOrder;

public class PayOrderHandler(
  IOrderRepository orderRepository,
  IPaymentRepository paymentRepository,
  IGatewayFactory gatewayFactory
) : IRequestHandler<PayOrderCommand, PayOrderResult> {
  public async Task<PayOrderResult> Handle(PayOrderCommand request, CancellationToken cancellationToken) {
    var order = await orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
    if (order == null) {
      throw new NotFoundException("Đơn hàng không tồn tại");
    }

    // Create new payment
    var paymentId = Guid.NewGuid();
    var newPayment = new Payment(request.OrderId, order.TotalAmount, request.Method, string.Empty);
    newPayment.SetId(paymentId);
    
    // Mark as success immediately for all payment methods
    newPayment.MarkSuccess();
    
    await paymentRepository.AddAsync(newPayment, cancellationToken);
    return new PayOrderResult(string.Empty);
  }
}