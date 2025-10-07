using MediatR;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategory;

public record GetCategoryCommand : IRequest<GetCategoryResult> {
  public Guid Id { get; init; }
}