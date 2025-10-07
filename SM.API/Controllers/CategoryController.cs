using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.UseCases.CategoryUC.Commands.AddCategory;
using SM.Application.UseCases.CategoryUC.Commands.RemoveCategory;
using SM.Application.UseCases.CategoryUC.Commands.UpdateCategory;
using SM.Application.UseCases.CategoryUC.Queries.GetCategories;
using SM.Application.UseCases.CategoryUC.Queries.GetCategory;

namespace SM.API.Controllers;

public class CategoryController(IMediator mediator) : BaseController {
  [HttpGet("{id:guid}")]
  public async Task<IActionResult> Get(Guid id) {
    var cmd = new GetCategoryCommand { Id = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Category);
  }

  [HttpGet]
  public async Task<IActionResult> GetList([FromQuery] GetCategoriesCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Categories, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] AddCategoryCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Category);
  }

  [HttpPut("{id:guid}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand cmd) {
    cmd = cmd with { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Remove(Guid id) {
    var cmd = new RemoveCategoryCommand { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }
}