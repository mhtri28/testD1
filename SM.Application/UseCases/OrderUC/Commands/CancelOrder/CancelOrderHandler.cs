using MediatR;
using SM.Application.Exceptions;
using SM.Core.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.CancelOrder;

public class CancelOrderHandler(IOrderRepository orderRepository)
  : IRequestHandler<CancelOrderCommand, CancelOrderResult> {
  public async Task<CancelOrderResult> Handle(CancelOrderCommand cmd, CancellationToken ct) {
    // 1. Get order by ID
    var order = await orderRepository.GetByIdAsync(cmd.OrderId, ct);
    if (order == null) {
      throw new NotFoundException("Không tìm thấy đơn hàng");
    }

    // 2. Cancel order (will throw InvalidStatusChangeException if not Pending)
    try {
      order.Cancel();
    } catch (InvalidStatusChangeException ex) {
      throw new BadRequestException(ex.Message);
    }

    // 3. Update order in database
    await orderRepository.UpdateAsync(order, ct);

    return new CancelOrderResult {
      Message = "Hủy đơn hàng thành công"
    };
  }
}
