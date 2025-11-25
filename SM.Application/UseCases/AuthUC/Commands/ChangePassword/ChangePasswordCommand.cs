using MediatR;

namespace SM.Application.UseCases.AuthUC.Commands.ChangePassword;

public record ChangePasswordCommand : IRequest<bool> {
  public string OldPassword { get; init; } = string.Empty;
  public string NewPassword { get; init; } = string.Empty;
}