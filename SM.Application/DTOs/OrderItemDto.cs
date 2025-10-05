namespace SM.Application.DTOs;

public class OrderItemDto : Dto {
  public int Id { get; init; }
  public int OrderId { get; init; }
  public int ProductId { get; init; }
  public int Quantity { get; init; }
  public decimal Price { get; init; }
  public decimal Subtotal { get; init; }
}