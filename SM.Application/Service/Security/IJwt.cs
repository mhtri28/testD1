using SM.Core.Entities;

namespace SM.Application.Service.Security;

public interface IJwt {
  public string GenerateToken(User user);
}