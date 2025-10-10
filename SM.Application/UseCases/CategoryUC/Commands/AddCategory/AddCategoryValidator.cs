using FluentValidation;

namespace SM.Application.UseCases.CategoryUC.Commands.AddCategory;

public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand> {
  public AddCategoryCommandValidator() {
    RuleFor(x => x.CategoryName)
      .NotEmpty().WithMessage("categoryName không được để trống")
      .MaximumLength(100).WithMessage("categoryName tối đa 100 ký tự");
  }
}