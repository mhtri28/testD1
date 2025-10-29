namespace SM.Application.DTOs;

public class OrderDto : Dto {
  public Guid CustomerId { get; init; }
  public string? CustomerName { get; init; }
  public Guid UserId { get; init; }
  public Guid? PromoId { get; init; }
  public string? PromoCode { get; init; }
  public DateTime OrderDate { get; init; }
  public string Status { get; init; } = "";
  public string TotalPrice { get; init; } = "";
  public decimal TotalAmount { get; init; }
  public decimal DiscountAmount { get; init; }
  public List<OrderItemDto> Items { get; init; } = [];
}