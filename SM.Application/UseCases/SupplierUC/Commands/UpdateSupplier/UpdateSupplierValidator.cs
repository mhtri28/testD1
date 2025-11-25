using FluentValidation;
using SM.Application.UseCases.SupplierUC.Commands.UpdateSupplier;

namespace SM.Application.UseCases.SupplierUC.Validators;

public class UpdateSupplierValidator : AbstractValidator<UpdateSupplierCommand>
{
    public UpdateSupplierValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id nhà cung cấp không được để trống.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên nhà cung cấp không được để trống.")
            .MaximumLength(200).WithMessage("Tên nhà cung cấp không được vượt quá 200 ký tự.");

        RuleFor(x => x.Phone)
            .MaximumLength(20).WithMessage("Số điện thoại không được vượt quá 20 ký tự.")
            .Matches(@"^\+?\d{8,15}$").When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Số điện thoại không hợp lệ. Vui lòng nhập số hợp lệ từ 8–15 chữ số.");

        RuleFor(x => x.Email)
            .MaximumLength(100).WithMessage("Email không được vượt quá 100 ký tự.")
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Địa chỉ email không hợp lệ.");

        RuleFor(x => x.Address)
            .MaximumLength(255).WithMessage("Địa chỉ không được vượt quá 255 ký tự.");
    }
}
