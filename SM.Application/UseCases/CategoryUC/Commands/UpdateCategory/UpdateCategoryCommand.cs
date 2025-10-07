using MediatR;

namespace SM.Application.UseCases.CategoryUC.Commands.UpdateCategory;

public record UpdateCategoryCommand : IRequest<Unit> {
  public Guid Id { get; init; }
  public string CategoryName { get; init; } = string.Empty;
}