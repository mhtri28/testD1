using SM.Application.UseCases.AuthUC.Commands.Login.Token;
using SM.Core.Entities;

namespace SM.Application.Service.Security;

public interface IJwt {
  public TokenResult GenerateToken(User user);
  public TokenResult GenerateRefreshToken(User user);
  public Guid ValidateToken(string token, bool isRefreshToken = false);
}