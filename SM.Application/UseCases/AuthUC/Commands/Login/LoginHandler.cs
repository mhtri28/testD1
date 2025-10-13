using MediatR;
using SM.Application.Exceptions;
using SM.Application.Service.Security;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Commands.Login;

public class LoginHandler(
  IUserRepository userRepository,
  IPasswordHasher passwordHasher,
  IJwt jwt
) : IRequestHandler<LoginCommand, LoginResult> {
  public async Task<LoginResult> Handle(LoginCommand cmd, CancellationToken ct) {
    var user = await userRepository.GetByUsernameAsync(cmd.Username);
    if (user == null || !passwordHasher.VerifyPassword(cmd.Password, user.Password)) {
      throw new NotFoundException("Thông tin đăng nhập không hợp lệ");
    }

    var token = jwt.GenerateToken(user);
    var refreshToken = jwt.GenerateRefreshToken(user);

    return new LoginResult {
      AccessToken = token,
      RefreshToken = refreshToken,
    };
  }
}