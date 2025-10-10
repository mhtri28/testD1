using SM.Application.DTOs;

namespace SM.Application.UseCases.PromotionUC.Commands.AddPromotion;

public record AddPromotionResult {
    public required PromotionDto Promotion { get; init; }
}
