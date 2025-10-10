using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrderById;

public class GetOrderByIdHandler(
  IOrderRepository orderRepository
) : IRequestHandler<GetOrderByIdQuery, GetOrderByIdResult> {
  public async Task<GetOrderByIdResult> Handle(GetOrderByIdQuery query, CancellationToken ct) {
    // 1. Get order by ID (include items)
    var order = await orderRepository.GetByIdAsync(query.OrderId, ct);
    if (order == null) {
      throw new NotFoundException("Không tìm thấy đơn hàng");
    }

    // 2. Map to DTO
    var mapper = new OrderMapper();
    var orderDto = mapper.ToDto(order);

    return new GetOrderByIdResult { Order = orderDto };
  }
}
