namespace SM.Application.DTOs;

public class PromotionDto : Dto {
  public int Id { get; init; }
  public string PromoCode { get; init; } = "";
  public string? Description { get; init; }
  public string DiscountType { get; init; } = "";
  public decimal DiscountValue { get; init; }
  public DateTime StartDate { get; init; }
  public DateTime EndDate { get; init; }
  public decimal MinOrderAmount { get; init; }
  public int UsageLimit { get; init; }
  public int UsedCount { get; init; }
  public string Status { get; init; } = "";
}