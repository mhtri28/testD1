using SM.Application.DTOs;

namespace SM.Application.UseCases.CategoryUC.Commands.AddCategory;

public record AddCategoryResult {
  public required CategoryDto Category { get; init; }
}