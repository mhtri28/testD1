using SM.Application.DTOs;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotion;

public record GetPromotionResult {
    public required PromotionDto Promotion { get; init; }
}
