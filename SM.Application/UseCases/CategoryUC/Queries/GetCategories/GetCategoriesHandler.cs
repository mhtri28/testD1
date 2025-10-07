using System.Linq.Expressions;
using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategories;

public class GetCategoriesHandler(
  ICategoryRepository categoryRepository
) : IRequestHandler<GetCategoriesCommand, GetCategoriesResult> {
  public async Task<GetCategoriesResult> Handle(GetCategoriesCommand cmd, CancellationToken ct) {
    Expression<Func<Category, bool>> criteria =
      x => string.IsNullOrEmpty(cmd.SearchTerm) || x.CategoryName.Contains(cmd.SearchTerm);

    var categories = await categoryRepository.GetByCriteriaAsync(criteria, cmd.Page, cmd.PageSize, ct);
    var mapper = new CategoryMapper();
    var categoryDtos = categories
      .Select(category => mapper.ToDto(category))
      .ToList();

    var total = await categoryRepository.CountAsync(criteria, ct);

    return new GetCategoriesResult {
      Categories = categoryDtos,
      Total = total
    };
  }
}