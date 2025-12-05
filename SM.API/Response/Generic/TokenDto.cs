using SM.Application.UseCases.AuthUC.Commands.Login.Token;
using SM.Core.Enums;

namespace SM.API.Response.Generic;

public record TokenDto(
  TokenResult AccessToken,
  TokenResult RefreshToken,
  Role Role,
  DateTime? ExpiresAt = null
);