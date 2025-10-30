using FluentValidation;

namespace SM.Application.UseCases.CategoryUC.Commands.UpdateCategory;

public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand> {
  public UpdateCategoryValidator() {
    RuleFor(x => x.Id)
      .NotEmpty().WithMessage("Id là bắt buộc");

    RuleFor(x => x.CategoryName)
      .NotEmpty().WithMessage("Tên danh mục là bắt buộc")
      .MaximumLength(200).WithMessage("Tên danh mục không được vượt quá 200 ký tự");
  }
}