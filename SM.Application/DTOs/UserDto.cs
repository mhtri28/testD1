namespace SM.Application.DTOs;

public class UserDto : Dto
{
  public string Username { get; init; } = "";
  public string? FullName { get; init; }
  public string Role { get; init; } = "";
  public string? Phone { get; init; }
  public string? Email { get; init; }
  public string? Address { get; init; }
  public DateTime CreatedAt { get; init; }
}