using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.SupplierUC.Commands.AddSupplier;
using SM.Application.UseCases.SupplierUC.Commands.RemoveSupplier;
using SM.Application.UseCases.SupplierUC.Commands.UpdateSupplier;
using SM.Application.UseCases.SupplierUC.Queries.GetSuppliers;
using SM.Application.UseCases.SupplierUC.Queries.GetSupplier;

namespace SM.API.Controllers;

public class SupplierController(IMediator mediator) : BaseController {
  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponseWithData<SupplierDto>), 200)]
  public async Task<IActionResult> Get(Guid id) {
    var cmd = new GetSupplierCommand { Id = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Supplier);
  }

  [HttpGet]
  [ProducesResponseType(typeof(ApiResponseWithDataList<SupplierDto>), 200)]
  public async Task<IActionResult> GetList([FromQuery] GetSuppliersCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Suppliers, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  [ProducesResponseType(typeof(ApiResponseWithData<SupplierDto>), 200)]
  public async Task<IActionResult> Create([FromBody] AddSupplierCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Supplier);
  }

  [HttpPut("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSupplierCommand cmd) {
    cmd = cmd with { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }

  [HttpDelete("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> Remove(Guid id) {
    var cmd = new RemoveSupplierCommand { Id = id };
    await mediator.Send(cmd);
    return AppResponse.OkNoData();
  }
}
