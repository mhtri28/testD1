using MediatR;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategories;

public record GetCategoriesCommand : IRequest<GetCategoriesResult> {
  public string SearchTerm { get; init; } = string.Empty;
  public int Page { get; init; } = 1;
  public int PageSize { get; init; } = 10;
}