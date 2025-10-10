using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.ApplyPromotion;

public class ApplyPromotionHandler(
  IOrderRepository orderRepository,
  IPromotionRepository promotionRepository
) : IRequestHandler<ApplyPromotionCommand, ApplyPromotionResult> {
  public async Task<ApplyPromotionResult> Handle(ApplyPromotionCommand cmd, CancellationToken ct) {
    // 1. Get order by ID (include items)
    var order = await orderRepository.GetByIdAsync(cmd.OrderId, ct);
    if (order == null) {
      throw new NotFoundException("Không tìm thấy đơn hàng");
    }

    // 2. Check order status - only allow apply promotion when Pending
    if (order.Status != OrderStatus.Pending) {
      throw new BadRequestException($"Không thể áp dụng mã giảm giá cho đơn hàng ở trạng thái '{order.Status}'. Chỉ có thể áp dụng khi đơn hàng ở trạng thái 'Pending'");
    }

    // 3. Check if order already has promotion
    if (order.PromoId != null) {
      throw new BadRequestException("Đơn hàng đã có mã giảm giá. Vui lòng xóa mã giảm giá hiện tại trước khi áp dụng mã mới");
    }

    // 4. Get promotion by promo code (Active + Valid at current time)
    // This query already filters: Status=Active, StartDate<=now, EndDate>=now, UsedCount<UsageLimit
    var promotion = await promotionRepository.GetActiveByPromoCodeAsync(cmd.PromoCode, ct);
    if (promotion == null) {
      throw new NotFoundException($"Không tìm thấy mã giảm giá khả dụng '{cmd.PromoCode}'. Mã có thể đã hết hạn, hết lượt sử dụng hoặc không tồn tại");
    }

    // 5. Check order total price >= MinOrderAmount
    if (order.TotalPrice < promotion.MinOrderAmount) {
      throw new BadRequestException(
        $"Đơn hàng chưa đủ điều kiện áp dụng mã giảm giá. " +
        $"Giá trị đơn hàng tối thiểu: {promotion.MinOrderAmount:N0} VNĐ. " +
        $"Giá trị đơn hàng hiện tại: {order.TotalPrice:N0} VNĐ"
      );
    }

    // 6. Calculate discount amount based on discount type
    decimal discountAmount;
    if (promotion.DiscountType == DiscountType.Percent) {
      // Validate percent value
      if (promotion.DiscountValue > 100 || promotion.DiscountValue <= 0) {
        throw new BadRequestException("Giá trị phần trăm giảm giá không hợp lệ");
      }
      
      // Calculate discount: TotalPrice * (DiscountValue / 100)
      discountAmount = order.TotalPrice * (promotion.DiscountValue / 100);
    } else { // DiscountType.Fixed
      // Validate fixed value
      if (promotion.DiscountValue <= 0) {
        throw new BadRequestException("Giá trị giảm giá không hợp lệ");
      }
      
      // Fixed discount amount
      discountAmount = promotion.DiscountValue;
    }

    // 7. Apply promotion to order (with max discount = TotalPrice)
    order.ApplyPromotion(promotion.Id, discountAmount);

    // 8. Increment promotion used count
    promotion.IncrementUsedCount();

    // 9. Update both order and promotion in database
    await orderRepository.UpdateAsync(order, ct);
    await promotionRepository.UpdateAsync(promotion, ct);

    // 10. Map to DTO and return
    var mapper = new OrderMapper();
    var orderDto = mapper.ToDto(order);

    return new ApplyPromotionResult {
      Order = orderDto,
      Message = $"Áp dụng mã giảm giá '{cmd.PromoCode}' thành công. Giảm giá: {order.DiscountAmount:N0} VNĐ",
      DiscountAmount = order.DiscountAmount
    };
  }
}
