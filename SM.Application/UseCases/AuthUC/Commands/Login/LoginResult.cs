using SM.Application.UseCases.AuthUC.Commands.Login.Token;

namespace SM.Application.UseCases.AuthUC.Commands.Login;

public record LoginResult
{
    public TokenResult AccessToken { get; set; } = new();
    public TokenResult RefreshToken { get; set; } = new();
}
