using SM.Application.UseCases.AuthUC.Commands.Login.Token;

namespace SM.Application.UseCases.AuthUC.Commands.RefreshToken;

public record RefreshTokenResult {
  public TokenResult AccessToken { get; set; } = new();
  public TokenResult RefreshToken { get; set; } = new();
}