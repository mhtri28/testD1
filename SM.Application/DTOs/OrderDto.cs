namespace SM.Application.DTOs;

public class OrderDto : Dto {
  public int Id { get; init; }
  public int CustomerId { get; init; }
  public int UserId { get; init; }
  public int? PromoId { get; init; }
  public DateTime OrderDate { get; init; }
  public string Status { get; init; } = "";
  public decimal TotalAmount { get; init; }
  public decimal DiscountAmount { get; init; }
  public List<OrderItemDto> OrderItems { get; init; } = [];
}