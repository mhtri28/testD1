using MediatR;

namespace SM.Application.UseCases.OrderUC.Queries.GetOrders;

public record GetOrdersCommand : IRequest<GetOrdersResult> {
  public int Page { get; init; } = 1;
  public int PageSize { get; init; } = 10;
  public Guid? CustomerId { get; init; }
  public string? Status { get; init; } // Pending, Paid, Canceled
  public DateTime? FromDate { get; init; }
  public DateTime? ToDate { get; init; }
}
