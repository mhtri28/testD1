using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.OrderUC.Commands.ApplyPromotion;
using SM.Application.UseCases.OrderUC.Commands.CancelOrder;
using SM.Application.UseCases.OrderUC.Commands.CreateOrder;
using SM.Application.UseCases.OrderUC.Commands.MarkOrderAsPaid;
using SM.Application.UseCases.OrderUC.Commands.PayOrder;
using SM.Application.UseCases.OrderUC.Commands.RemovePromotion;
using SM.Application.UseCases.OrderUC.Queries.GetCurrentPendingOrders;
using SM.Application.UseCases.OrderUC.Queries.GetOrderById;
using SM.Application.UseCases.OrderUC.Queries.GetOrders;
using SM.Core.Enums;
using SM.Application.Service.Security;

namespace SM.API.Controllers;

[Authorize]
public class OrderController(IMediator mediator, ICurrentUser currentUser) : BaseController
{
  [HttpGet]
  [ProducesResponseType(typeof(ApiResponseWithData<GetCurrentPendingOrdersResult>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> GetList([FromQuery] GetOrdersCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Orders, cmd.Page, cmd.PageSize, result.Total, result.Message);
  }

  [HttpGet("{id:guid}")]
  [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> GetById(Guid id)
  {
    var query = new GetOrderByIdQuery { OrderId = id };
    var result = await mediator.Send(query);
    return AppResponse.Ok(result.Order, "Lấy thông tin đơn hàng thành công");
  }

  [HttpGet("get-order-current")]
  [ProducesResponseType(typeof(ApiResponseWithDataList<OrderDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> GetOrderCurrent()
  {
    var result = await mediator.Send(new GetCurrentPendingOrdersQuery());
    return AppResponse.Ok(result, "Lấy đơn hàng chưa hoàn thành trong ngày thành công");
  }

  [HttpGet("history")]
  [ProducesResponseType(typeof(ApiResponseWithDataList<OrderDto>), 200)]
  public async Task<IActionResult> GetHistory([FromQuery] GetOrdersCommand cmd)
  {
    cmd = cmd with { CustomerName = currentUser.FullName };
    var result = await mediator.Send(cmd);
    return AppResponse.OkList(result.Orders, cmd.Page, cmd.PageSize, result.Total, result.Message);
  }


  [HttpPost]
  [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Create([FromBody] CreateOrderCommand cmd)
  {
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Order, "Tạo đơn hàng thành công");
  }

  [HttpPut("{id:guid}/apply-promotion")]
  [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> ApplyPromotion(Guid id, [FromBody] ApplyPromotionRequest request)
  {
    var cmd = new ApplyPromotionCommand
    {
      OrderId = id,
      PromoCode = request.PromoCode
    };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Order, result.Message);
  }

  [HttpPut("{id:guid}/remove-promotion")]
  [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> RemovePromotion(Guid id)
  {
    var cmd = new RemovePromotionCommand { OrderId = id };
    var result = await mediator.Send(cmd);
    return AppResponse.Ok(result.Order, result.Message);
  }

  [HttpPut("{id:guid}/mark-as-paid")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 409)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> MarkAsPaid(Guid id)
  {
    var cmd = new MarkOrderAsPaidCommand { OrderId = id };
    var result = await mediator.Send(cmd);
    return AppResponse.OkNoData(result.Message);
  }

  [HttpPut("{id:guid}/cancel")]
  [ProducesResponseType(typeof(ApiResponse), 200)]
  [ProducesResponseType(typeof(ApiErrorResponse), 400)]
  [ProducesResponseType(typeof(ApiErrorResponse), 401)]
  [ProducesResponseType(typeof(ApiErrorResponse), 404)]
  [ProducesResponseType(typeof(ApiErrorResponse), 500)]
  public async Task<IActionResult> Cancel(Guid id)
  {
    var cmd = new CancelOrderCommand { OrderId = id };
    var result = await mediator.Send(cmd);
    return AppResponse.OkNoData(result.Message);
  }

  [HttpPut("{id:guid}/pay/{method}")]
  [ProducesResponseType(typeof(ApiResponseWithData<string>), 200)]
  public async Task<IActionResult> PayOrder(Guid id, PaymentMethod method)
  {
    var command = new PayOrderCommand { OrderId = id, Method = method };
    var result = await mediator.Send(command);
    return AppResponse.Ok(result.PaymentUrl, "Tạo link thanh toán thành công!");
  }
}