using SM.Application.DTOs;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategories;

public record GetCategoriesResult {
  public List<CategoryDto> Categories { get; init; } = [];
  public int Total { get; init; }
}