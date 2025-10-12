using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.UseCases.ProductUC.Commands.AddProduct;
using SM.Application.UseCases.ProductUC.Commands.RemoveProduct;
using SM.Application.UseCases.ProductUC.Commands.UpdateProduct;
using SM.Application.UseCases.ProductUC.Queries.GetProducts;
using SM.Application.UseCases.ProductUC.Queries.GetProduct;

namespace SM.API.Controllers;

public class ProductController(IMediator mediator) : BaseController {
  [HttpGet("{id:guid}")]
  public async Task<IActionResult> Get(Guid id) {
    var cmd = new GetProductCommand { Id = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Product);
  }

  [HttpGet]
  public async Task<IActionResult> GetList([FromQuery] GetProductsCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Products, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] AddProductCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Product);
  }

  [HttpPut("{id:guid}")]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand cmd) {
    cmd = cmd with { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Remove(Guid id) {
    var cmd = new RemoveProductCommand { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }
}
