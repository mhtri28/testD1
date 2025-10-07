namespace SM.Application.UseCases.AuthUC.Commands.Login;

public record LoginResult {
  public string AccessToken { get; init; }
}