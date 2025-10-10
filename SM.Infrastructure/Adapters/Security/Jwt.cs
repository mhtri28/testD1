using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SM.Application.Service.Security;
using SM.Application.UseCases.AuthUC.Commands.Login.Token;
using SM.Core.Entities;

namespace SM.Infrastructure.Adapters.Security;

public class Jwt(IConfiguration config) : IJwt
{
    public TokenResult GenerateToken(User user)
    {
        var secretKey = config["Jwt:Secret"]!;
        if (string.IsNullOrWhiteSpace(secretKey))
            throw new SystemException("Missing configuration: Jwt:Secret");

        var issuer = config["Jwt:Issuer"]!;
        var audience = config["Jwt:Audience"]!;
        var expiresMinutes = int.TryParse(config["Jwt:ExpiresInMinutes"], out var exp) ? exp : 1440;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(expiresMinutes);

        var claims = new List<Claim>
        {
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

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenResult
        {
            Token = accessToken,
            ExpiresAt = expires
        };
    }

    public TokenResult GenerateRefreshToken(User user)
    {
        var secretKey = config["Jwt:Secret"]!;
        var issuer = config["Jwt:Issuer"]!;
        var audience = config["Jwt:Audience"]!;
        var refreshDays = int.TryParse(config["Jwt:RefreshTokenExpiresInDays"], out var days) ? days : 7;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddDays(refreshDays);

        var claims = new List<Claim>
        {
            new("Id", user.Id.ToString()),
            new("Username", user.Username),
            new("FullName", user.FullName ?? string.Empty),
            new("Role", user.Role.ToString()),
            new("TokenType", "Refresh")
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: expires,
            signingCredentials: creds
        );

        var refreshToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenResult
        {
            Token = refreshToken,
            ExpiresAt = expires
        };
    }
}
