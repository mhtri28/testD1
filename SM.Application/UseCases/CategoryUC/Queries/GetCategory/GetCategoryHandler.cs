using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Queries.GetCategory;

public class GetCategoryHandler(
  ICategoryRepository categoryRepository
) : IRequestHandler<GetCategoryCommand, GetCategoryResult> {
  public async Task<GetCategoryResult> Handle(GetCategoryCommand cmd, CancellationToken ct) {
    var category = await categoryRepository.GetByIdAsync(cmd.Id, ct);

    if (category == null) {
      throw new NotFoundException($"Không tìm thấy thể loại với Id: {cmd.Id}");
    }

    var mapper = new CategoryMapper();
    var categoryDto = mapper.ToDto(category);
    return new GetCategoryResult { Category = categoryDto };
  }
}