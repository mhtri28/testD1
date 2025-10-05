namespace SM.Application.DTOs;

public class CustomerDto : Dto {
  public int Id { get; init; }
  public string Name { get; init; } = "";
  public string? Phone { get; init; }
  public string? Email { get; init; }
  public string? Address { get; init; }
  public DateTime CreatedAt { get; init; }
}