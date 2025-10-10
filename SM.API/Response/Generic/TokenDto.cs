using SM.Application.UseCases.AuthUC.Commands.Login.Token;

namespace SM.API.Response.Generic;

public record TokenDto(
  TokenResult AccessToken,
  TokenResult RefreshToken,
  DateTime? ExpiresAt = null
);