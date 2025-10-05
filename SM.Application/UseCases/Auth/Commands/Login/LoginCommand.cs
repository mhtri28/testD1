using MediatR;

namespace SM.Application.UseCases.Auth.Commands.Login;

public record LoginCommand : IRequest<LoginResult> {
  public string Username { get; init; }
  public string Password { get; init; }
}