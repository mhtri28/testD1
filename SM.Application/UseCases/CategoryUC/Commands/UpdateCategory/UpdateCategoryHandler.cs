using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Commands.UpdateCategory;

public class UpdateCategoryHandler(
  ICategoryRepository categoryRepository
) : IRequestHandler<UpdateCategoryCommand, Unit> {
  public async Task<Unit> Handle(UpdateCategoryCommand cmd, CancellationToken ct) {
    var category = await categoryRepository.GetByIdAsync(cmd.Id, ct);
    if (category == null) {
      throw new NotFoundException("Không tìm thấy thể loại sản phẩm");
    }

    category.UpdateCategoryName(cmd.CategoryName);
    await categoryRepository.UpdateAsync(category, ct);
    return Unit.Value;
  }
}