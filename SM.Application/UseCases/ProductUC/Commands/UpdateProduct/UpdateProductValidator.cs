using FluentValidation;

namespace SM.Application.UseCases.ProductUC.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
          .NotEmpty().WithMessage("Id sản phẩm là bắt buộc");

        RuleFor(x => x.CategoryId)
          .NotEmpty().WithMessage("CategoryId là bắt buộc");

        RuleFor(x => x.SupplierId)
          .NotEmpty().WithMessage("SupplierId là bắt buộc");

        RuleFor(x => x.ProductName)
          .MaximumLength(200).WithMessage("Tên sản phẩm không được vượt quá 200 ký tự")
          .When(x => !string.IsNullOrEmpty(x.ProductName));

        RuleFor(x => x.Price)
          .GreaterThan(0).WithMessage("Giá sản phẩm phải lớn hơn 0")
          .When(x => x.Price.HasValue);

        RuleFor(x => x.Unit)
          .MaximumLength(50).WithMessage("Đơn vị không được vượt quá 50 ký tự")
          .When(x => !string.IsNullOrEmpty(x.Unit));

        RuleFor(x => x.Barcode)
          .MaximumLength(100).WithMessage("Barcode không được vượt quá 100 ký tự")
          .When(x => !string.IsNullOrEmpty(x.Barcode));
    }
}
