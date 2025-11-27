using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.UserUC.Commands.AddUser;
using SM.Application.UseCases.UserUC.Commands.UpdateUser;
using SM.Application.UseCases.UserUC.Queries.GetAllUser;

namespace SM.API.Controllers;

public class UserController(IMediator mediator) : BaseController
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithData<UserDto>), 200)]
    public async Task<IActionResult> GetAllUsers([FromQuery] int PageNumber, [FromQuery] int PageSize)
    {
        var result = await mediator.Send(new GetAllUserQuery(PageNumber, PageSize));
        return AppResponse.Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<UserDto>), 200)]
    public async Task<IActionResult> AddUser([FromBody] AddUserCommand request)
    {
        var result = await mediator.Send(request);
        return AppResponse.Ok(result);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<UserDto>), 200)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand request)
    {
        request = request with { Id = id };
        var result = await mediator.Send(request);
        return AppResponse.Ok(result);
    }


}
