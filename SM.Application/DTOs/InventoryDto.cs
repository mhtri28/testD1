namespace SM.Application.DTOs;

public class InventoryDto : Dto {
  public int Id { get; init; }
  public int ProductId { get; init; }
  public int Quantity { get; init; }
  public DateTime UpdatedAt { get; init; }
}