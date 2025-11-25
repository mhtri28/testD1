using FluentValidation;

namespace SM.Application.UseCases.CategoryUC.Commands.RemoveCategory;

public class RemoveCategoryValidator : AbstractValidator<RemoveCategoryCommand> {
  public RemoveCategoryValidator() {
    RuleFor(x => x.Id)
      .NotEmpty().WithMessage("Id là bắt buộc");
  }
}