using MediatR;

namespace SM.Application.UseCases.AuthUC.Commands.Login;

public record LoginCommand : IRequest<LoginResult> {
  public string UserName { get; init; } = string.Empty;
  public string Password { get; init; } = string.Empty;
}