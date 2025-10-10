using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using SM.Application.Behaviors;
using SM.Application.Service;
using SM.Application.UseCases;

namespace SM.API.Extensions.Controller;

public static class ControllerConfig {
  public static IServiceCollection AddController(this IServiceCollection services) {
    services
      .AddControllers(options => {
        var policy = new AuthorizationPolicyBuilder(JwtBearerDefaults.AuthenticationScheme)
          .RequireAuthenticatedUser()
          .Build();
        options.Filters.Add(new AuthorizeFilter(policy));
      })
      .AddJsonOptions(options => {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
      });

    services
      .AddRouting(options => {
        options.LowercaseUrls = true;
        options.LowercaseQueryStrings = false;
      })
      .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IApplicationMarker).Assembly))
      .AddValidatorsFromAssemblyContaining<IValidationMarker>()
      .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));


    return services;
  }
}