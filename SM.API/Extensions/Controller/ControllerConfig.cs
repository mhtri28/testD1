using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using SM.API.Controller.DirectCall.Filters;
using SM.Application.Service;

namespace SM.API.Extensions.Controller;

public static class ControllerConfig {
  public static IServiceCollection AddController(this IServiceCollection services) {
    services.AddControllers(options => {
      var policy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build();
      options.Filters.Add(new AuthorizeFilter(policy));
      options.Filters.Add<ValidationFilter>();
    }).AddJsonOptions(options => {
      options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
      options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
      options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

    services.AddRouting(options => {
      options.LowercaseUrls = true;
      options.LowercaseQueryStrings = false;
    }).AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IApplicationMarker).Assembly));

    return services;
  }
}