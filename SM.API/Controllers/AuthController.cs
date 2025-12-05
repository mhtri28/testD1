using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.UseCases.AuthUC.Commands.ChangePassword;
using SM.Application.UseCases.AuthUC.Commands.Login;
using SM.Application.UseCases.AuthUC.Commands.RefreshToken;
using SM.Application.UseCases.AuthUC.Commands.RegisterCustomer;
using SM.Application.UseCases.AuthUC.Queries.GetProfile;

namespace SM.API.Controllers;

[Authorize]
public class AuthController(IMediator mediator) : BaseController
{
  [HttpPost("login")]
  [AllowAnonymous]
  [ProducesResponseType(typeof(ApiResponseWithData<TokenDto>), 200)]
  public async Task<IActionResult> Login([FromBody] LoginCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return AppResponse.OkToken(result.AccessToken, result.RefreshToken, result.Role, message: "Đăng nhập thành công");
  }

  [HttpPost("refresh-token")]
  [AllowAnonymous]
  [ProducesResponseType(typeof(ApiResponseWithData<LoginResult>), 200)]
  public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result, message: "Refresh token thành công");
  }

  [HttpPost("register-customer")]
  [AllowAnonymous]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> RegisterCustomer([FromBody] RegisterCustomerCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return AppResponse.OkNoData(result.Message);
  }

  [HttpPost("change-password")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return result
        ? AppResponse.Ok(result, message: "Đổi mật khẩu thành công")
        : AppResponse.BadRequest("Đổi mật khẩu thất bại");
  }

  [HttpGet("me")]
  [ProducesResponseType(typeof(ApiResponseWithData<GetProfileResult>), 200)]
  public async Task<IActionResult> GetProfile()
  {
    var result = await mediator.Send(new GetProfileQuery());
    return AppResponse.Ok(result, message: "Lấy thông tin người dùng thành công");
  }
}