using MediatR;

namespace SM.Application.UseCases.PromotionUC.Commands.RemovePromotion;

public class RemovePromotionCommand : IRequest<Unit> {
    public Guid Id { get; init; }
}
