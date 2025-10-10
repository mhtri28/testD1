using MediatR;
using SM.Application.Mapper;
using SM.Application.UseCases.CategoryUC.Commands.AddCategory;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Commands.AddPromotion;

public class AddPromotionHandler(IPromotionRepository promotionRepository) : IRequestHandler<AddPromotionCommand, AddPromotionResult> {
    public async Task<AddPromotionResult> Handle(AddPromotionCommand cmd, CancellationToken ct) {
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
            throw new ArgumentException("Thông tin khuyến mãi không hợp lệ");

        var addedPromotion = await promotionRepository.AddAsync(promotion, ct);
        var mapper = new PromotionMapper();
        var promotionDto = mapper.ToDto(addedPromotion);
        return new AddPromotionResult { Promotion = promotionDto };
    }
}
