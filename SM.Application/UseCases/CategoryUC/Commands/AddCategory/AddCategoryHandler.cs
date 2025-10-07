using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Commands.AddCategory;

public class AddCategoryHandler(
  ICategoryRepository categoryRepository
) : IRequestHandler<AddCategoryCommand, AddCategoryResult> {
  public async Task<AddCategoryResult> Handle(AddCategoryCommand cmd, CancellationToken ct) {
    var category = await categoryRepository.AddAsync(new Category(cmd.CategoryName), ct);
    var mapper = new CategoryMapper();
    var categoryDto = mapper.ToDto(category);
    return new AddCategoryResult { Category = categoryDto };
  }
}