using FluentValidation;

namespace SM.Application.UseCases.OrderUC.Commands.ApplyPromotion;

public class ApplyPromotionValidator : AbstractValidator<ApplyPromotionCommand> {
  public ApplyPromotionValidator() {
    RuleFor(x => x.OrderId)
      .NotEmpty().WithMessage("OrderId không được để trống");

    RuleFor(x => x.PromoCode)
      .NotEmpty().WithMessage("Mã giảm giá không được để trống")
      .MaximumLength(50).WithMessage("Mã giảm giá không được vượt quá 50 ký tự");
  }
}

public class ApplyPromotionRequestValidator : AbstractValidator<ApplyPromotionRequest> {
  public ApplyPromotionRequestValidator() {
    RuleFor(x => x.PromoCode)
      .NotEmpty().WithMessage("Mã giảm giá không được để trống")
      .MaximumLength(50).WithMessage("Mã giảm giá không được vượt quá 50 ký tự");
  }
}
