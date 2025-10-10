using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Commands.ApplyPromotion;

public class ApplyPromotionResult {
  public OrderDto Order { get; set; } = null!;
  public string Message { get; set; } = string.Empty;
  public decimal DiscountAmount { get; set; }
}
