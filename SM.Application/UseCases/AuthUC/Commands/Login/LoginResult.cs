using SM.Application.UseCases.AuthUC.Commands.Login.Token;
using SM.Core.Enums;

namespace SM.Application.UseCases.AuthUC.Commands.Login;

public record LoginResult
{
    public TokenResult AccessToken { get; set; } = new();
    public TokenResult RefreshToken { get; set; } = new();
    public Role Role { get; set; }
}
