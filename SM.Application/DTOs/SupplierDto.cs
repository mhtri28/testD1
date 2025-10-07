namespace SM.Application.DTOs;

public class SupplierDto : Dto {
  public string Name { get; init; } = "";
  public string? Phone { get; init; }
  public string? Email { get; init; }
  public string? Address { get; init; }
}