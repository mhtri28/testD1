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
    private TokenResult GenerateJwtToken(User user, TimeSpan expiresIn, string? tokenType = null)
    {
        var secretKey = config["Jwt:Secret"]!;
        var issuer = config["Jwt:Issuer"]!;
        var audience = config["Jwt:Audience"]!;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.Add(expiresIn);

        var claims = new List<Claim>
    {
        new("Id", user.Id.ToString()),
        new("Username", user.Username),
        new("FullName", user.FullName ?? string.Empty),
        new("Role", user.Role.ToString())
    };

        if (!string.IsNullOrEmpty(tokenType))
            claims.Add(new("TokenType", tokenType));

        var token = new JwtSecurityToken(issuer, audience, claims, expires: expires, signingCredentials: creds);
        return new TokenResult
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expires
        };
    }
    public TokenResult GenerateToken(User user)
        => GenerateJwtToken(user, TimeSpan.FromMinutes(
            int.TryParse(config["Jwt:ExpiresInMinutes"], out var exp) ? exp : 1440));

    public TokenResult GenerateRefreshToken(User user)
        => GenerateJwtToken(user, TimeSpan.FromDays(
            int.TryParse(config["Jwt:RefreshTokenExpiresInDays"], out var days) ? days : 7),
            "Refresh");

}
