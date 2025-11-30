using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.ProductUC.Commands.AddProduct;
using SM.Application.UseCases.ProductUC.Commands.RemoveProduct;
using SM.Application.UseCases.ProductUC.Commands.UpdateProduct;
using SM.Application.UseCases.ProductUC.Queries.GetProducts;
using SM.Application.UseCases.ProductUC.Queries.GetProduct;

namespace SM.API.Controllers;

public class ProductController(IMediator mediator) : BaseController {
  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponseWithData<ProductDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Get(Guid id) {
    var cmd = new GetProductCommand { Id = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Product, "Lấy thông tin sản phẩm thành công");
  }

  [HttpGet]
  [ProducesResponseType(typeof(ApiResponseWithDataList<ProductDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> GetList([FromQuery] GetProductsCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Products, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  [ProducesResponseType(typeof(ApiResponseWithData<ProductDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Create([FromBody] AddProductCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Product, "Tạo sản phẩm thành công");
  }

  [HttpPut("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand cmd) {
    cmd = cmd with { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData("Cập nhật sản phẩm thành công");
  }

  [HttpDelete("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Remove(Guid id) {
    var cmd = new RemoveProductCommand { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData("Xóa sản phẩm thành công");
  }
}
