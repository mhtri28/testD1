namespace SM.API.Response.Generic;

public record TokenDto(
  string AccessToken,
  string? RefreshToken = null,
  DateTime? ExpiresAt = null
);