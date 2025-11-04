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
    var orderId = request.OrderId;
    var paymentMethod = request.Method;
    var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
    if (order == null) {
      throw new NotFoundException("Đơn hàng không tồn tại");
    }

    var totalAmount = order.TotalAmount;

    var payment = await paymentRepository.GetByOrderIdAsync(orderId, request.Method, cancellationToken);
    if (payment != null) {
      return new PayOrderResult(payment.Url ?? string.Empty);
    }

    var gateway = gatewayFactory.Create(paymentMethod);
    var paymentId = Guid.NewGuid();
    var url = gateway.GetPaymentUrl(totalAmount, paymentId, orderId);

    var newPayment = new Payment(orderId, totalAmount, paymentMethod, url);
    newPayment.SetId(paymentId);
    await paymentRepository.AddAsync(newPayment, cancellationToken);
    return new PayOrderResult(newPayment.Url ?? string.Empty);
  }
}