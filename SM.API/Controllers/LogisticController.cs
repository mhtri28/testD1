using MediatR;
using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.API.Response.Generic;
using SM.Application.DTOs;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrder;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenue;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenueNMonth;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrderStatus;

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

        [HttpGet]
        [Route("logisticRevenue")]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataRevenue([FromQuery] LogisticDataRevenueQueries logisticDataRevenueQueries)
        {
            var result = await mediator.Send(logisticDataRevenueQueries);
            return AppResponse.Ok(result);
        }

        [HttpGet]
        [Route("logisticRevenueNMonth")]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataRevenueNMonth([FromQuery] LogisticDataRevenueNMonthQueries query)
        {
            var result = await mediator.Send(query);
            return AppResponse.Ok(result);
        }

        [HttpGet]
        [Route("logisticOrderStatus")]
        [ProducesResponseType(typeof(ApiResponseWithData<OrderDto>), 200)]
        public async Task<IActionResult> LogisticDataOrderStatus([FromQuery] LogisticDataOrderStatusQueries query)
        {
            var result = await mediator.Send(query);
            return AppResponse.Ok(result);
        }
    }
}
