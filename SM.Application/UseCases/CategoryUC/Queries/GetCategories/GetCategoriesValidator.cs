using FluentValidation;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategories;

public class GetCategoriesValidator : AbstractValidator<GetCategoriesQuery> {
  public GetCategoriesValidator() {
    RuleFor(x => x.Page)
      .GreaterThan(0).WithMessage("Page phải lớn hơn 0");

    RuleFor(x => x.PageSize)
      .InclusiveBetween(1, 100).WithMessage("PageSize phải từ 1 đến 100");

    RuleFor(x => x.SearchTerm)
      .MaximumLength(200).WithMessage("SearchTerm không được vượt quá 200 ký tự");
  }
}