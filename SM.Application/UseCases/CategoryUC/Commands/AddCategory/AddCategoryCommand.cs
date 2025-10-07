using MediatR;

namespace SM.Application.UseCases.CategoryUC.Commands.AddCategory;

public record AddCategoryCommand : IRequest<AddCategoryResult> {
  public string CategoryName { get; init; } = string.Empty;
}