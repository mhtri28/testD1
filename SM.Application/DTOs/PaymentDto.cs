namespace SM.Application.DTOs;

public class PaymentDto : Dto {
  public Guid OrderId { get; init; }
  public decimal Amount { get; init; }
  public string PaymentMethod { get; init; } = "";
  public string Status { get; init; } = "";
  public DateTime PaymentDate { get; init; }
}