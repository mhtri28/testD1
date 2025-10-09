using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.UseCases.OrderUC.Commands.CreateOrder;

namespace SM.API.Controllers;

[Authorize]
public class OrderController(IMediator mediator) : BaseController {
  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateOrderCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Order, message: "Tạo đơn hàng thành công");
  }
}
