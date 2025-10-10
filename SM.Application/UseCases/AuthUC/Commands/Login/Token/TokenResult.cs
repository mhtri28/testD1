namespace SM.Application.UseCases.AuthUC.Commands.Login.Token;

public class TokenResult
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}