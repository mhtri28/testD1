using SM.Application.DTOs;

namespace SM.Application.UseCases.AuthUC.Queries.GetProfile;

public record GetProfileResult {
  public UserDto User { get; init; } = null!;
}