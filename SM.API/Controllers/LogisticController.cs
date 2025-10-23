using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer;

namespace SM.API.Controllers
{
    public class LogisticController(IMediator mediator) : BaseController
    {
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataCustomer([FromQuery] LogisticDataCustomerQueries logisticDataCustomerQueries)
        {
            var result = await mediator.Send(logisticDataCustomerQueries);
            return AppResponse.Ok(result);
        }
    }
}
