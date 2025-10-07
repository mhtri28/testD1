namespace SM.Application.DTOs;

public class InventoryDto : Dto {
  public Guid ProductId { get; init; }
  public int Quantity { get; init; }
  public DateTime UpdatedAt { get; init; }
}