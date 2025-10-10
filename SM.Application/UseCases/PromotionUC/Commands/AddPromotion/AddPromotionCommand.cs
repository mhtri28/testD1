using MediatR;
using SM.Core.Enums;

namespace SM.Application.UseCases.PromotionUC.Commands.AddPromotion;

public record AddPromotionCommand : IRequest<AddPromotionResult> {
    public string PromoCode { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DiscountType DiscountType { get; init; }
    public decimal DiscountValue { get; init; }
    public decimal MinOrderAmount { get; init; }
    public int UsageLimit { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}
