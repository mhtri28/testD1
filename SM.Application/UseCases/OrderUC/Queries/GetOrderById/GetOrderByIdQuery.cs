using MediatR;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrderById;

public class GetOrderByIdQuery : IRequest<GetOrderByIdResult> {
  public Guid OrderId { get; set; }
}
