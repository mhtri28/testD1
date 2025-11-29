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
          .NotEmpty().WithMessage("Tên sản phẩm là bắt buộc")
          .MaximumLength(200).WithMessage("Tên sản phẩm không được vượt quá 200 ký tự");


        RuleFor(x => x.Url)
          .NotEmpty().WithMessage("Url sản phẩm là bắt buộc");


        RuleFor(x => x.Price)
          .GreaterThan(0).WithMessage("Giá sản phẩm phải lớn hơn 0");

        RuleFor(x => x.Unit)
             .NotEmpty().WithMessage("Đơn vị là bắt buộc")
          .MaximumLength(50).WithMessage("Đơn vị không được vượt quá 50 ký tự");


        RuleFor(x => x.Barcode)
          .MaximumLength(100).WithMessage("Barcode không được vượt quá 100 ký tự");

        RuleFor(x => x.Quantity)
          .GreaterThanOrEqualTo(0).When(x => x.Quantity.HasValue)
          .WithMessage("Số lượng phải lớn hơn hoặc bằng 0");
    }
}
