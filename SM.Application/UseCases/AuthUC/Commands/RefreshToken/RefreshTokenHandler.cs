using MediatR;
using SM.Application.Exceptions;
using SM.Application.Service.Security;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Commands.RefreshToken;

public class RefreshTokenHandler(
  IUserRepository userRepository,
  IJwt jwt
) : IRequestHandler<RefreshTokenCommand, RefreshTokenResult> {
  public async Task<RefreshTokenResult> Handle(RefreshTokenCommand cmd, CancellationToken ct) {
    if (string.IsNullOrWhiteSpace(cmd.RefreshToken)) {
      throw new BadRequestException("Cần có refresh token");
    }

    var id = jwt.ValidateToken(cmd.RefreshToken, true);

    var user = await userRepository.GetByIdAsync(id, ct);
    if (user == null) {
      throw new NotFoundException("Không tìm thấy người dùng");
    }

    var accessToken = jwt.GenerateToken(user);
    var refreshToken = jwt.GenerateRefreshToken(user);


    return new RefreshTokenResult {
      AccessToken = accessToken,
      RefreshToken = refreshToken
    };
  }
}