using MediatR;
using SM.Application.UseCases.AuthUC.Commands.Login;

namespace SM.Application.UseCases.AuthUC.Commands.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResult>;