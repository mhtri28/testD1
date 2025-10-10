using SM.Application.DTOs;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotions;

public record GetPromotionsResult {
    public List<PromotionDto> Promotions { get; init; } = [];
    public int Total { get; init; }
}