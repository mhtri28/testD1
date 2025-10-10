using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.PromotionUC.Commands.AddPromotion;
using SM.Application.UseCases.PromotionUC.Commands.RemovePromotion;
using SM.Application.UseCases.PromotionUC.Commands.UpdatePromotion;
using SM.Application.UseCases.PromotionUC.Queries.GetPromotion;
using SM.Application.UseCases.PromotionUC.Queries.GetPromotions;

namespace SM.API.Controllers;

public class PromotionController(IMediator mediator) : BaseController {
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponseWithData<PromotionDto>), 200)]
    public async Task<IActionResult> Get(Guid id) {
        var cmd = new GetPromotionCommand { Id = id };
        var result = await mediator.Send(cmd);
        return AppResponse.Ok(result.Promotion);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponseWithDataList<PromotionDto>), 200)]
    public async Task<IActionResult> GetList([FromQuery] GetPromotionsCommand cmd) {
        var result = await mediator.Send(cmd);
        return AppResponse.OkList(result.Promotions, cmd.Page, cmd.PageSize, result.Total);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponseWithData<PromotionDto>), 200)]
    public async Task<IActionResult> Create([FromBody] AddPromotionCommand cmd) {
        var result = await mediator.Send(cmd);
        return AppResponse.Ok(result.Promotion);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePromotionCommand cmd) {
        cmd = cmd with { Id = id };
        await mediator.Send(cmd);
        return AppResponse.OkNoData();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> Remove(Guid id) {
        var cmd = new RemovePromotionCommand { Id = id };
        await mediator.Send(cmd);
        return AppResponse.OkNoData();
    }
}
