using MediatR;

namespace SM.Application.UseCases.OrderUC.Queries.GetCurrentPendingOrders;

public record GetCurrentPendingOrdersQuery : IRequest<GetCurrentPendingOrdersResult>;


