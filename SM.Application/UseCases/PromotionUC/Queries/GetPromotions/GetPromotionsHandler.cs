using System.Linq.Expressions;
using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotions;

public class GetPromotionsHandler(IPromotionRepository promotionRepository) : IRequestHandler<GetPromotionsCommand, GetPromotionsResult> {
    public async Task<GetPromotionsResult> Handle(GetPromotionsCommand cmd, CancellationToken ct) {
        Expression<Func<Promotion, bool>> criteria = x =>
            (string.IsNullOrEmpty(cmd.SearchTerm)
             || x.PromoCode.Contains(cmd.SearchTerm)
             || (x.Description != null && x.Description.Contains(cmd.SearchTerm)))
            && (!cmd.Status.HasValue || x.Status == cmd.Status.Value)
            && (!cmd.DiscountType.HasValue || x.DiscountType == cmd.DiscountType.Value);

        var promotions = await promotionRepository.GetByCriteriaAsync(criteria, cmd.Page, cmd.PageSize, ct);
        promotions = promotions
            .OrderByDescending(x => x.Status.ToString() == "Active")
            .ThenBy(x => x.EndDate)                       
            .ThenByDescending(x => x.StartDate)           
            .ToList();
        
        var mapper = new PromotionMapper();
        var promotionDtos = promotions
            .Select(promotion => mapper.ToDto(promotion))
            .ToList();

        var total = await promotionRepository.CountAsync(criteria, ct);

        return new GetPromotionsResult
        {
            Promotions = promotionDtos,
            Total = total
        };
    }
}
