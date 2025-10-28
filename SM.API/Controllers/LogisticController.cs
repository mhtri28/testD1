using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrder;

namespace SM.API.Controllers
{
    public class LogisticController(IMediator mediator) : BaseController
    {
        [HttpGet]
        [Route("logisticCustomer")]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataCustomer([FromQuery] LogisticDataCustomerQueries logisticDataCustomerQueries)
        {
            var result = await mediator.Send(logisticDataCustomerQueries);
            return AppResponse.Ok(result);
        }

        [HttpGet]
        [Route("logisticOrder")]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataOrder([FromQuery] LogisticDataOrderQueries logisticDataOrderQueries)
        {
            var result = await mediator.Send(logisticDataOrderQueries);
            return AppResponse.Ok(result);
        }
    }
}
