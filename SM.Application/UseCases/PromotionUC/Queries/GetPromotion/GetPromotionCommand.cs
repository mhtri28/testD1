using MediatR;

namespace SM.Application.UseCases.PromotionUC.Queries.GetPromotion;

public record GetPromotionCommand : IRequest<GetPromotionResult> {
    public Guid Id { get; init; }
}
