using MediatR;
using SM.Application.Mapper;
using SM.Application.Exceptions;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Commands.AddPromotion;

public class AddPromotionHandler(IPromotionRepository promotionRepository) : IRequestHandler<AddPromotionCommand, AddPromotionResult> {
    public async Task<AddPromotionResult> Handle(AddPromotionCommand cmd, CancellationToken ct)
    {
        var isExistingPromoCode = await promotionRepository.ExistsByPromoCodeAsync(cmd.PromoCode, ct);
        if (isExistingPromoCode)
            throw new BadRequestException("Mã khuyến mãi đã tồn tại!");
        
        var promotion = new Promotion(
            cmd.PromoCode,
            cmd.Description,
            cmd.DiscountType,
            cmd.DiscountValue,
            cmd.StartDate,
            cmd.EndDate,
            cmd.MinOrderAmount,
            cmd.UsageLimit
        );
        
        if (!promotion.IsValid())
            throw new UnprocessableException("Giới hạn sử dụng phải lớn hơn hoặc bằng số lượng đã sử dụng!");

        var addedPromotion = await promotionRepository.AddAsync(promotion, ct);
        var mapper = new PromotionMapper();
        var promotionDto = mapper.ToDto(addedPromotion);
        return new AddPromotionResult { Promotion = promotionDto };
    }
}
