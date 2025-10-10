using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.UseCases.AuthUC.Commands.Login;

namespace SM.API.Controllers;

public class AuthController(IMediator mediator) : BaseController {
  [HttpPost("login")]
  [AllowAnonymous]
  [ProducesResponseType(typeof(ApiResponseWithData<TokenDto>), 200)]
  public async Task<IActionResult> Login([FromBody] LoginCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkToken(result.AccessToken, result.RefreshToken, message: "Đăng nhập thành công");
  }
}