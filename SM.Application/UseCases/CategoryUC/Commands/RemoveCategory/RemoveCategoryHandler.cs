using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Commands.RemoveCategory;

public class RemoveCategoryHandler(
  ICategoryRepository categoryRepository
) : IRequestHandler<RemoveCategoryCommand, Unit> {
  public async Task<Unit> Handle(RemoveCategoryCommand cmd, CancellationToken ct) {
    var category = await categoryRepository.GetByIdAsync(cmd.Id, ct);
    if (category == null) {
      throw new NotFoundException("Không tìm thấy thể loại sản phẩm");
    }

    await categoryRepository.DeleteAsync(category, ct);
    return Unit.Value;
  }
}