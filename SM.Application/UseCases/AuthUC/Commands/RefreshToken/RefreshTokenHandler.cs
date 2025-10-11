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
            throw new BadRequestException("Cần có refresh token");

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
                throw new UnauthorizedException("Loại token không hợp lệ");

            var id = principal.FindFirst("Id")?.Value;
            if (id is null) throw new UnauthorizedException("Token claims không hợp lệ");

            var user = await userRepository.GetByIdAsync(Guid.Parse(id));
            if (user == null)
                throw new NotFoundException("Không tìm thấy người dùng");

            var accessToken = jwt.GenerateToken(user);
            var refreshToken = jwt.GenerateRefreshToken(user);

            return new RefreshTokenResult
            {
                AccessToken = accessToken
            };
        }
        catch (SecurityTokenExpiredException)
        {
            throw new UnauthorizedException("Refresh token đã hết hạn");
        }
        catch (Exception)
        {
            throw new UnauthorizedException("Refresh token không hợp lệ");
        }
    }
}
