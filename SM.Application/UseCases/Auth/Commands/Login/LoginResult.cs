namespace SM.Application.UseCases.Auth.Commands.Login;

public record LoginResult {
  public string Token { get; init; }
}