namespace SM.Application.DTOs;

public class OrderItemDto : Dto {
  public Guid OrderId { get; init; }
  public Guid ProductId { get; init; }
  public int Quantity { get; init; }
  public decimal Price { get; init; }
  public decimal Subtotal { get; init; }
}