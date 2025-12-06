using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.CustomerUC.Commands.AddCustomer;
using SM.Application.UseCases.CustomerUC.Commands.RemoveCustomer;
using SM.Application.UseCases.CustomerUC.Commands.UpdateCustomer;
using SM.Application.UseCases.CustomerUC.Queries.GetCustomers;
using SM.Application.UseCases.CustomerUC.Queries.GetCustomer;
using SM.Application.UseCases.AuthUC.Commands.UpdateProfile;

namespace SM.API.Controllers;

public class CustomerController(IMediator mediator) : BaseController
{
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<CustomerDto>), 200)]
    public async Task<IActionResult> Get(Guid id)
    {
        var cmd = new GetCustomerCommand { Id = id };
        var result = await mediator.Send(cmd);
        return AppResponse.Ok(result.Customer);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithDataList<CustomerDto>), 200)]
    public async Task<IActionResult> GetList([FromQuery] GetCustomersCommand cmd)
    {
        var result = await mediator.Send(cmd);
        return AppResponse.OkList(result.Customers, cmd.Page, cmd.PageSize, result.Total);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<CustomerDto>), 200)]
    public async Task<IActionResult> Create([FromBody] AddCustomerCommand cmd)
    {
        var result = await mediator.Send(cmd);
        return AppResponse.Ok(result.Customer);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCustomerCommand cmd)
    {
        cmd = cmd with { Id = id };
        await mediator.Send(cmd);
        return AppResponse.OkNoData();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> Remove(Guid id)
    {
        var cmd = new RemoveCustomerCommand { Id = id };
        await mediator.Send(cmd);
        return AppResponse.OkNoData();
    }

    [HttpPut("update-profile")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand cmd)
    {
        var result = await mediator.Send(cmd);
        return result
            ? AppResponse.Ok(result, message: "Cập nhât thông tin người dùng thành công")
            : AppResponse.BadRequest("Cập nhât thông tin người dùng thất bại");
  }
}