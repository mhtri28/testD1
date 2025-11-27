using FluentValidation;
using SM.Application.UseCases.PromotionUC.Commands.UpdatePromotion;
using SM.Core.Enums;

namespace SM.Application.UseCases.PromotionUC.Validators;

public class UpdatePromotionValidator : AbstractValidator<UpdatePromotionCommand>
{
    public UpdatePromotionValidator()
    {
        RuleFor(x => x.PromoCode)
            .NotEmpty().WithMessage("Mã khuyến mãi không được để trống.")
            .MaximumLength(50).WithMessage("Mã khuyến mãi không được vượt quá 50 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(255).WithMessage("Mô tả không được vượt quá 255 ký tự.");

        RuleFor(x => x.DiscountValue)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Giá trị giảm không được để trống.")
            .GreaterThan(0).WithMessage("Giá trị giảm phải lớn hơn 0.")
            .Must((model, value) => ValidateDiscountValue(model.DiscountType, value))
            .WithMessage("Nếu là phần trăm thì DiscountValue phải ≤ 100.");

        RuleFor(x => x.MinOrderAmount)
            .GreaterThanOrEqualTo(0).WithMessage("Giá trị đơn hàng tối thiểu phải ≥ 0.");
        
        RuleFor(x => x.DiscountValue)
            .Must((model, discount) => 
                model.DiscountType != DiscountType.Fixed ||
                discount <= model.MinOrderAmount)
            .WithMessage("Giá trị giảm không được lớn hơn giá trị đơn hàng tối thiểu (áp dụng cho loại Fixed).");

        RuleFor(x => x.UsageLimit)
            .GreaterThan(0).WithMessage("Giới hạn sử dụng phải lớn hơn 0.");

        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Trạng thái không hợp lệ.")
            .Must(status => status == PromotionStatus.Active || status == PromotionStatus.Inactive)
            .WithMessage("Trạng thái chỉ có thể là 'Active' hoặc 'Inactive'.");

        When(x => x.Status == PromotionStatus.Active, () =>
        {
            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Ngày bắt đầu không được để trống.")
                .Must(date => date.Date >= DateTime.Now.Date)
                .WithMessage("Ngày bắt đầu không được nằm trong quá khứ.");

            RuleFor(x => x.EndDate)
                .NotEmpty().WithMessage("Ngày kết thúc không được để trống.")
                .Must(date => date.Date >= DateTime.Now.Date)
                .WithMessage("Ngày kết thúc không được nằm trong quá khứ.");

            RuleFor(x => x)
                .Must(x => x.EndDate >= x.StartDate)
                .WithMessage("Ngày kết thúc không được sớm hơn ngày bắt đầu.");
        });
    }

    private bool ValidateDiscountValue(DiscountType type, decimal value)
    {
        return type switch
        {
            DiscountType.Percent => value > 0 && value <= 100,
            DiscountType.Fixed => value > 0,
            _ => false
        };
    }
}
