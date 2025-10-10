using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SM.API.Extensions.HttpContext.Implements;
using SM.API.Response;
using SM.Application.Service.Security;

namespace SM.API.Extensions.HttpContext;

public static class HttpContextConfig {
  public static IServiceCollection AddHttpContext(this IServiceCollection services, IConfiguration config) {
    services
      .AddHttpContextAccessor()
      .AddScoped<ICurrentUser, CurrentUser>()
      .AddAuthentication(options => {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
      })
      .AddJwtBearer(options => {
        options.RequireHttpsMetadata = true;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters {
          ValidateIssuer = true,
          ValidateAudience = true,
          ValidateLifetime = true,
          ValidateIssuerSigningKey = true,
          ValidIssuer = config["Jwt:Issuer"],
          ValidAudience = config["Jwt:Audience"],
          IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["Jwt:Secret"]!)
          )
        };
        options.Events = new JwtBearerEvents {
          OnChallenge = context => {
            context.HandleResponse();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 401;
            var result = AppResponse.Unauthorized("Token không hợp lệ hoặc hết hạn");
            return context.Response.WriteAsJsonAsync(result.Value);
          }
        };
      });
    return services;
  }
}