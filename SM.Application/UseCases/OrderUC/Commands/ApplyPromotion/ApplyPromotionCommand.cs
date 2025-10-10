using MediatR;

namespace SM.Application.UseCases.OrderUC.Commands.ApplyPromotion;

public class ApplyPromotionCommand : IRequest<ApplyPromotionResult> {
  public Guid OrderId { get; set; }
  public string PromoCode { get; set; } = string.Empty;
}

public class ApplyPromotionRequest {
  public string PromoCode { get; set; } = string.Empty;
}
