namespace SM.Application.DTOs;

public class OrderItemDto : Dto
{
  public Guid ProductId { get; init; }
  public string? ProductName { get; init; }
  public string? Url { get; init; }
  public int Quantity { get; init; }
  public decimal Price { get; init; }
  public decimal Subtotal { get; init; }
}