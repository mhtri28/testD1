using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.UseCases.AuthUC.Commands.Login;

namespace SM.API.Controllers;

public class AuthController(IMediator mediator) : BaseController {
  [HttpPost("login")]
  [AllowAnonymous]
  public async Task<IActionResult> Login([FromBody] LoginCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkToken(result.AccessToken, message: "Đăng nhập thành công");
  }
}