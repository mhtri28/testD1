using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.Exceptions;
using SM.Application.UseCases.PromotionUC.Commands.AddPromotion;
using SM.Application.UseCases.PromotionUC.Commands.RemovePromotion;
using SM.Application.UseCases.PromotionUC.Commands.UpdatePromotion;
using SM.Application.UseCases.PromotionUC.Queries.GetPromotion;
using SM.Application.UseCases.PromotionUC.Queries.GetPromotions;
using SM.Core.Exceptions;

namespace SM.API.Controllers;

public class PromotionController(IMediator mediator) : BaseController {
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id) {
        try {
            var cmd = new GetPromotionCommand { Id = id };
            var result = await mediator.Send(cmd);
            return AppResponse.Ok(result.Promotion);
        }
        catch (Exception ex) {
            return AppResponse.InternalServerError(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetPromotionsCommand cmd) {
        try {
            var result = await mediator.Send(cmd);
            return AppResponse.OkList(result.Promotions, cmd.Page, cmd.PageSize, result.Total);
        }
        catch (Exception ex) {
            return AppResponse.InternalServerError(ex.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddPromotionCommand cmd) {
        try {
            var result = await mediator.Send(cmd);
            return AppResponse.Ok(result.Promotion);
        }
        catch (ArgumentException ex) {
            return AppResponse.BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException ex) {
            return AppResponse.Unauthorized(ex.Message);
        }
        catch (Exception ex) {
            return AppResponse.InternalServerError(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePromotionCommand cmd) {
        try {
            cmd = cmd with { Id = id };
            await mediator.Send(cmd);
            return AppResponse.OkNoData();
        }
        catch (ArgumentException ex) {
            return AppResponse.BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException ex) {
            return AppResponse.Unauthorized(ex.Message);
        }
        catch (Exception ex) {
            return AppResponse.InternalServerError(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Remove(Guid id) {
        try {
            var cmd = new RemovePromotionCommand { Id = id };
            await mediator.Send(cmd);
            return AppResponse.OkNoData();
        }
        catch (InvalidOperationException ex) {
            return AppResponse.BadRequest(ex.Message);
        }
        catch (NotFoundException ex) {
            return AppResponse.BadRequest(ex.Message);
        }
        catch (UnauthorizedAccessException ex) {
            return AppResponse.Unauthorized(ex.Message);
        }
        catch (Exception ex) {
            return AppResponse.InternalServerError(ex.Message);
        }
    }
}
