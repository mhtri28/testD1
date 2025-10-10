using System.IdentityModel.Tokens.Jwt;
using System.Text;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SM.Application.Exceptions;
using SM.Application.Service.Security;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Commands.RefreshToken;

public class RefreshTokenHandler(
    IUserRepository userRepository,
    IJwt jwt,
    IConfiguration config
) : IRequestHandler<RefreshTokenCommand, RefreshTokenResult>
{
    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand cmd, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cmd.RefreshToken))
            throw new BadRequestException("Refresh token is required");

        var tokenHandler = new JwtSecurityTokenHandler();
        var secretKey = config["Jwt:Secret"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

        var validationParams = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidIssuer = config["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = config["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            var principal = tokenHandler.ValidateToken(cmd.RefreshToken, validationParams, out var validatedToken);
            var jwtToken = (JwtSecurityToken)validatedToken;

            var tokenType = jwtToken.Claims.FirstOrDefault(c => c.Type == "TokenType")?.Value;
            if (tokenType != "Refresh")
                throw new UnauthorizedException("Invalid token type");

            var id = principal.FindFirst("Id")?.Value;
            if (id is null) throw new UnauthorizedException("Invalid token claims");

            var user = await userRepository.GetByIdAsync(Guid.Parse(id));
            if (user == null)
                throw new NotFoundException("User not found");

            var accessToken = jwt.GenerateToken(user);
            var refreshToken = jwt.GenerateRefreshToken(user);

            return new RefreshTokenResult
            {
                AccessToken = accessToken
            };
        }
        catch (SecurityTokenExpiredException)
        {
            throw new UnauthorizedException("Refresh token has expired");
        }
        catch (Exception)
        {
            throw new UnauthorizedException("Invalid refresh token");
        }
    }
}
