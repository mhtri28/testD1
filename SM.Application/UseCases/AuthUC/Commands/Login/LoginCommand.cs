using MediatR;

namespace SM.Application.UseCases.AuthUC.Commands.Login;

public record LoginCommand : IRequest<LoginResult> {
  public string Username { get; init; } = string.Empty;
  public string Password { get; init; } = string.Empty;
}