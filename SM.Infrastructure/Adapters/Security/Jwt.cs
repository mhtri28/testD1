using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SM.Application.Service.Security;
using SM.Core.Entities;

namespace SM.Infrastructure.Adapters.Security;

public class Jwt(IConfiguration config) : IJwt {
  public string GenerateToken(User user) {
    var secretKey = config["Jwt:Secret"]!;
    if (string.IsNullOrWhiteSpace(secretKey)) {
      throw new SystemException("Missing configuration: Jwt:Secret");
    }

    var issuer = config["Jwt:Issuer"]!;
    var audience = config["Jwt:Audience"]!;
    var expiresMinutes = int.TryParse(config["Jwt:ExpiresInMinutes"], out var exp) ? exp : 1440;

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

    var claims = new List<Claim> {
      new("Id", user.Id.ToString()),
      new("Username", user.Username),
      new("FullName", user.FullName ?? string.Empty),
      new("Role", user.Role.ToString())
    };

    var token = new JwtSecurityToken(
      issuer,
      audience,
      claims,
      expires: expires,
      signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}