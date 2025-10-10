using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Commands.RemovePromotion;

public class RemovePromotionResult {
  public OrderDto Order { get; set; } = null!;
  public string Message { get; set; } = string.Empty;
}
