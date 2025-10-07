using MediatR;

namespace SM.Application.UseCases.CategoryUC.Commands.RemoveCategory;

public record RemoveCategoryCommand : IRequest<Unit> {
  public Guid Id { get; init; }
}