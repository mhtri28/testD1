using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace SM.API.Extensions.Swagger;

public static class SwaggerDoc {
  public static IServiceCollection AddSwagger(this IServiceCollection services) {
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(c => {
      c.SwaggerDoc("v1", new OpenApiInfo {
        Title = "DOTNET API",
        Version = "v1",
        Description = "API Documentation"
      });
      c.DocInclusionPredicate((docName, apiDesc) =>
        string.Equals(apiDesc.GroupName, docName, StringComparison.OrdinalIgnoreCase)
      );
      // c.TagActionsBy(api => [api.ActionDescriptor.RouteValues["controller"]]);

      var jwtScheme = new OpenApiSecurityScheme {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập access token vào ô dưới: `Bearer {token}`",
        Reference = new OpenApiReference {
          Type = ReferenceType.SecurityScheme,
          Id = JwtBearerDefaults.AuthenticationScheme
        }
      };

      c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, jwtScheme);
      c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        { jwtScheme, Array.Empty<string>() }
      });
    });

    return services;
  }
}