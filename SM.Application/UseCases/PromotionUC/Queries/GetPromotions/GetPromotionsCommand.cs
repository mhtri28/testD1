using MediatR;
using SM.Core.Enums;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotions;

public record GetPromotionsCommand : IRequest<GetPromotionsResult> {
    public string SearchTerm { get; init; } = string.Empty;
    public PromotionStatus? Status { get; init; }     
    public DiscountType? DiscountType { get; init; } 
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}