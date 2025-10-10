using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.CategoryUC.Commands.AddCategory;
using SM.Application.UseCases.CategoryUC.Commands.RemoveCategory;
using SM.Application.UseCases.CategoryUC.Commands.UpdateCategory;
using SM.Application.UseCases.CategoryUC.Queries.GetCategories;
using SM.Application.UseCases.CategoryUC.Queries.GetCategory;

namespace SM.API.Controllers;

public class CategoryController(IMediator mediator) : BaseController {
  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponseWithData<CategoryDto>), 200)]
  public async Task<IActionResult> Get(Guid id) {
    var cmd = new GetCategoryCommand { Id = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Category);
  }

  [HttpGet]
  [ProducesResponseType(typeof(ApiResponseWithDataList<CategoryDto>), 200)]
  public async Task<IActionResult> GetList([FromQuery] GetCategoriesCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Categories, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  [ProducesResponseType(typeof(ApiResponseWithData<CategoryDto>), 200)]
  public async Task<IActionResult> Create([FromBody] AddCategoryCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Category);
  }

  [HttpPut("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand cmd) {
    cmd = cmd with { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }

  [HttpDelete("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> Remove(Guid id) {
    var cmd = new RemoveCategoryCommand { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }
}