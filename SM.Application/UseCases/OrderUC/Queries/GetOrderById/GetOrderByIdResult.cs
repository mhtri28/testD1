using SM.Application.DTOs;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrderById;

public class GetOrderByIdResult {
  public OrderDto Order { get; set; } = null!;
}
