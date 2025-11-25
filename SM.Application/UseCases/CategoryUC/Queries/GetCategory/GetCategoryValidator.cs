using FluentValidation;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategory;

public class GetCategoryValidator : AbstractValidator<GetCategoryQuery> {
  public GetCategoryValidator() {
    RuleFor(x => x.Id)
      .NotEmpty().WithMessage("Id là bắt buộc");
  }
}