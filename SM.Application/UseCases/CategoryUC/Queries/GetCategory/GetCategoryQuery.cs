using MediatR;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategory;

public record GetCategoryQuery : IRequest<GetCategoryResult> {
  public Guid Id { get; init; }
}