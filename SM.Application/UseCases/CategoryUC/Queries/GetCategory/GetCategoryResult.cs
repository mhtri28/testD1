using SM.Application.DTOs;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategory;

public record GetCategoryResult {
  public required CategoryDto Category { get; init; }
}