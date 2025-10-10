using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotion;

public class GetPromotionHandler(IPromotionRepository promotionRepository) : IRequestHandler<GetPromotionCommand, GetPromotionResult> {
    public async Task<GetPromotionResult> Handle(GetPromotionCommand cmd, CancellationToken ct) {
        var promotion = await promotionRepository.GetByIdAsync(cmd.Id, ct);

        if (promotion == null) {
            throw new NotFoundException($"Không tìm thấy khuyến mãi với Id: {cmd.Id}");
        }

        var mapper = new PromotionMapper();
        var promotionDto = mapper.ToDto(promotion);
        return new GetPromotionResult { Promotion = promotionDto };
    }
}