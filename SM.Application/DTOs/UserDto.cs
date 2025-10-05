namespace SM.Application.DTOs;

public class UserDto : Dto {
  public int Id { get; init; }
  public string Username { get; init; } = "";
  public string? FullName { get; init; }
  public string Role { get; init; } = "";
  public DateTime CreatedAt { get; init; }
}