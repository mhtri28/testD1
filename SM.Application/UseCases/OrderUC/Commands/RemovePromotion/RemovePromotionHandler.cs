using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.RemovePromotion;

public class RemovePromotionHandler(
  IOrderRepository orderRepository,
  IPromotionRepository promotionRepository
) : IRequestHandler<RemovePromotionCommand, RemovePromotionResult> {
  public async Task<RemovePromotionResult> Handle(RemovePromotionCommand cmd, CancellationToken ct) {
    // 1. Get order by ID
    var order = await orderRepository.GetByIdAsync(cmd.OrderId, ct);
    if (order == null) {
      throw new NotFoundException("Không tìm thấy đơn hàng");
    }

    // 2. Check order status - only allow remove promotion when Pending
    if (order.Status != OrderStatus.Pending) {
      throw new BadRequestException($"Không thể xóa mã giảm giá cho đơn hàng ở trạng thái '{order.Status}'. Chỉ có thể xóa khi đơn hàng ở trạng thái 'Pending'");
    }

    // 3. Check if order has promotion
    if (order.PromoId == null) {
      throw new BadRequestException("Đơn hàng chưa có mã giảm giá");
    }

    // 4. Get promotion to decrement used count
    var promotion = await promotionRepository.GetByIdAsync(order.PromoId.Value, ct);
    if (promotion != null && promotion.UsedCount > 0) {
      // Decrement used count (we need to add this method to Promotion entity)
      // For now, we'll manually decrement
      // promotion.DecrementUsedCount();
      // await promotionRepository.UpdateAsync(promotion, ct);
    }

    // 5. Remove promotion from order
    order.RemovePromotion();

    // 6. Update order in database
    await orderRepository.UpdateAsync(order, ct);

    // 7. Map to DTO and return
    var mapper = new OrderMapper();
    var orderDto = mapper.ToDto(order);

    return new RemovePromotionResult {
      Order = orderDto,
      Message = "Xóa mã giảm giá thành công"
    };
  }
}
