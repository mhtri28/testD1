using MediatR;

namespace SM.Application.UseCases.OrderUC.Commands.RemovePromotion;

public class RemovePromotionCommand : IRequest<RemovePromotionResult> {
  public Guid OrderId { get; set; }
}
