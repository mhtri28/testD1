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

    // Check if payment already exists for VnPay
    if (request.Method == Core.Enums.PaymentMethod.BankTransfer) {
      var existingPayment = await paymentRepository.GetByOrderIdAsync(
        request.OrderId, 
        request.Method, 
        cancellationToken
      );
      
      if (existingPayment != null) {
        return new PayOrderResult(existingPayment.Url ?? string.Empty);
      }
    }

    // Create new payment
    var paymentId = Guid.NewGuid();
    var paymentUrl = request.Method == Core.Enums.PaymentMethod.BankTransfer
      ? gatewayFactory.Create(request.Method).GetPaymentUrl(order.TotalAmount, paymentId, request.OrderId)
      : string.Empty;

    var newPayment = new Payment(request.OrderId, order.TotalAmount, request.Method, paymentUrl);
    newPayment.SetId(paymentId);
    
    // Mark as success immediately for Cash payment
    if (request.Method == Core.Enums.PaymentMethod.Cash) {
      newPayment.MarkSuccess();
    }
    
    await paymentRepository.AddAsync(newPayment, cancellationToken);
    return new PayOrderResult(newPayment.Url ?? string.Empty);
  }
}