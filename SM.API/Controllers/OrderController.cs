using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.UseCases.OrderUC.Commands.CancelOrder;
using SM.Application.UseCases.OrderUC.Commands.CreateOrder;
using SM.Application.UseCases.OrderUC.Commands.MarkOrderAsPaid;
using SM.Application.UseCases.OrderUC.Queries.GetOrders;

namespace SM.API.Controllers;

[Authorize]
public class OrderController(IMediator mediator) : BaseController {
  [HttpGet]
  public async Task<IActionResult> GetList([FromQuery] GetOrdersCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Orders, cmd.Page, cmd.PageSize, result.Total);
  }

  [HttpPost]
  public async Task<IActionResult> Create([FromBody] CreateOrderCommand cmd) {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Order, message: "Tạo đơn hàng thành công");
  }

  [HttpPut("{id:guid}/mark-as-paid")]
  public async Task<IActionResult> MarkAsPaid(Guid id) {
    var cmd = new MarkOrderAsPaidCommand { OrderId = id };
    var result = await mediator.Send(cmd);
    return AppResponse.OkNoData(message: result.Message);
  }

  [HttpPut("{id:guid}/cancel")]
  public async Task<IActionResult> Cancel(Guid id) {
    var cmd = new CancelOrderCommand { OrderId = id };
    var result = await mediator.Send(cmd);
    return AppResponse.OkNoData(message: result.Message);
  }
}
