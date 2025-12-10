using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Commands.UpdatePromotion;

public class UpdatePromotionHandler(IPromotionRepository promotionRepository) : IRequestHandler<UpdatePromotionCommand, Unit> {
    public async Task<Unit> Handle(UpdatePromotionCommand cmd, CancellationToken ct) {
        var promotion = await promotionRepository.GetByIdAsync(cmd.Id, ct);
        if (promotion == null) {
            throw new NotFoundException("Không tìm thấy khuyến mãi");
        }
        
        var isExistingPromoCode = await promotionRepository.ExistsByPromoCodeExceptIdAsync(cmd.PromoCode, cmd.Id, ct);
        if (isExistingPromoCode)
            throw new BadRequestException("Mã khuyến mãi đã tồn tại!");
        
        if (!promotion.IsValid())
            throw new UnprocessableException("Giới hạn sử dụng phải lớn hơn hoặc bằng số lượng đã sử dụng!");
                
        promotion.UpdatePromotion(
            cmd.PromoCode,
            cmd.Description,
            cmd.DiscountType,
            cmd.DiscountValue,
            cmd.StartDate,
            cmd.EndDate,
            cmd.MinOrderAmount,
            cmd.UsageLimit,
            cmd.Status
        );
        await promotionRepository.UpdateAsync(promotion, ct);
        return Unit.Value;
    }
}
