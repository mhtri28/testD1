using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using SM.API.Response.Generic;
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

    services.Configure<ApiBehaviorOptions>(options => {
      options.InvalidModelStateResponseFactory = context => {
        var firstError = context.ModelState
          .Values
          .SelectMany(v => v.Errors)
          .Select(e => e.ErrorMessage)
          .FirstOrDefault();

        var errors = context.ModelState
          .Where(e => e.Value?.Errors.Count > 0)
          .ToDictionary(
            kvp => JsonNamingPolicy.CamelCase.ConvertName(kvp.Key),
            kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
          );


        var message = !string.IsNullOrEmpty(firstError)
          ? firstError
          : "Dữ liệu gửi lên không hợp lệ (thiếu trường hoặc sai định dạng).";

        var response = new ApiErrorResponse(
          message,
          400,
          errors
        );

        return new BadRequestObjectResult(response);
      };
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