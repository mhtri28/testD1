namespace SM.Application.UseCases.OrderUC.Commands.CancelOrder;

public record CancelOrderResult {
  public required string Message { get; init; }
}
