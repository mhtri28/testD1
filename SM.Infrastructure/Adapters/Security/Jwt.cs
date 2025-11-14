using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SM.Application.Exceptions;
using SM.Application.Service.Security;
using SM.Application.UseCases.AuthUC.Commands.Login.Token;
using SM.Core.Entities;

namespace SM.Infrastructure.Adapters.Security;

public class Jwt(IConfiguration config) : IJwt {
  public TokenResult GenerateToken(User user) {
    return GenerateJwtToken(user,
      TimeSpan.FromMinutes(int.TryParse(config["Jwt:ExpiresInMinutes"], out var exp) ? exp : 1440)
    );
  }

  public TokenResult GenerateRefreshToken(User user) {
    return GenerateJwtToken(
      user,
      TimeSpan.FromDays(int.TryParse(config["Jwt:RefreshTokenExpiresInDays"], out var days) ? days : 7),
      "Refresh"
    );
  }

  public Guid ValidateToken(string token, bool isRefreshToken = false) {
    var tokenHandler = new JwtSecurityTokenHandler();
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secret"]!));

    var validationParameters = new TokenValidationParameters {
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = key,
      ValidateIssuer = true,
      ValidIssuer = config["Jwt:Issuer"]!,
      ValidateAudience = true,
      ValidAudience = config["Jwt:Audience"]!,
      ValidateLifetime = true,
      ClockSkew = TimeSpan.Zero
    };

    try {
      var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

      var tokenTypeClaim = principal.FindFirst("TokenType");
      if (isRefreshToken && tokenTypeClaim?.Value != "Refresh") {
        throw new UnauthorizedException("Token không hợp lệ: Không phải Refresh Token.");
      }

      var idClaim = principal.FindFirst("Id");
      if (idClaim == null) {
        throw new UnauthorizedException("Token không hợp lệ: Thiếu thông tin 'Id'.");
      }

      if (Guid.TryParse(idClaim.Value, out var userId)) {
        return userId;
      }

      throw new UnauthorizedException("Token không hợp lệ: Id không đúng định dạng.");
    } catch (SecurityTokenExpiredException) {
      throw new UnauthorizedException("Token đã hết hạn.");
    } catch (SecurityTokenInvalidSignatureException) {
      throw new UnauthorizedException("Chữ ký token không hợp lệ.");
    } catch (UnauthorizedException ex) {
      throw;
    } catch (Exception ex) {
      throw new UnauthorizedException("Token không hợp lệ");
    }
  }

  private TokenResult GenerateJwtToken(User user, TimeSpan expiresIn, string? tokenType = null) {
    var secretKey = config["Jwt:Secret"]!;
    var issuer = config["Jwt:Issuer"]!;
    var audience = config["Jwt:Audience"]!;

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var expires = DateTime.UtcNow.Add(expiresIn);

    var claims = new List<Claim> {
      new("Id", user.Id.ToString()),
      new("Username", user.Username),
      new("FullName", user.FullName ?? string.Empty),
      new("Role", user.Role.ToString())
    };

    if (!string.IsNullOrEmpty(tokenType)) {
      claims.Add(new Claim("TokenType", tokenType));
    }

    var token = new JwtSecurityToken(issuer, audience, claims, expires: expires, signingCredentials: creds);
    return new TokenResult {
      Token = new JwtSecurityTokenHandler().WriteToken(token),
      ExpiresAt = expires
    };
  }
}