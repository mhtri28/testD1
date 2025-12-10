using Microsoft.AspNetCore.Mvc;
using SM.API.Response;
using SM.Application.Exceptions;
using SM.Core.Exceptions;
using SM.Infrastructure.Exceptions;

namespace SM.API.Middlewares;

public class ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger) {
  public async Task InvokeAsync(HttpContext context) {
    try {
      await next(context);
    } catch (DomainException ex) {
      await HandleDomainExceptionAsync(context, ex);
    } catch (AppException ex) {
      await HandleAppExceptionAsync(context, ex);
    } catch (InfrastructureException ex) {
      await HandleInfrastructureExceptionAsync(context, ex);
    } catch (Exception ex) {
      await HandleGenericExceptionAsync(context, ex);
    }
  }

  private async Task HandleDomainExceptionAsync(HttpContext context, DomainException ex) {
    logger.LogError(ex, "Domain exception: {Message}", ex.Message);

    var result = ex switch {
      InvalidPromotionException => AppResponse.BadRequest(ex.Message),
      InvalidStatusChangeException => AppResponse.BadRequest(ex.Message),
      OutOfStockException => AppResponse.BadRequest(ex.Message),
      PromotionUpdateException => AppResponse.BadRequest(ex.Message),
      _ => AppResponse.InternalServerError()
    };
    context.Response.ContentType = "application/json";
    context.Response.StatusCode = result.StatusCode ?? 500;
    await result.ExecuteResultAsync(new ActionContext { HttpContext = context });
  }

  private async Task HandleAppExceptionAsync(HttpContext context, AppException ex) {
    logger.LogError(ex, "Application exception: {Message}", ex.Message);

    var result = ex switch {
      BadRequestException => AppResponse.BadRequest(ex.Message),
      UnauthorizedException => AppResponse.Unauthorized(ex.Message),
      ForbiddenException => AppResponse.Forbidden(ex.Message),
      NotFoundException => AppResponse.NotFound(ex.Message),
      ConflictException => AppResponse.Conflict(ex.Message),
      UnprocessableException => AppResponse.UnprocessableEntity(ex.Message),
      AppValidationException avex => AppResponse.UnprocessableEntity(avex.Message, avex.Details),
      _ => AppResponse.InternalServerError()
    };
    context.Response.ContentType = "application/json";
    context.Response.StatusCode = result.StatusCode ?? 500;
    await result.ExecuteResultAsync(new ActionContext { HttpContext = context });
  }

  private async Task HandleInfrastructureExceptionAsync(HttpContext context, InfrastructureException ex) {
    logger.LogError(ex, "Infrastructure exception: {Message}", ex.Message);

    var result = ex switch {
      DeleteNotAllowedException => AppResponse.Conflict(ex.Message),
      DatabaseUpdateException => AppResponse.InternalServerError(ex.Message),
      ExternalServiceException => AppResponse.InternalServerError(ex.Message),
      _ => AppResponse.InternalServerError()
    };
    context.Response.ContentType = "application/json";
    context.Response.StatusCode = result.StatusCode ?? 500;
    await result.ExecuteResultAsync(new ActionContext { HttpContext = context });
  }

  private async Task HandleGenericExceptionAsync(HttpContext context, Exception ex) {
    logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

    var result = ex switch {
      UnauthorizedAccessException => AppResponse.Unauthorized(ex.Message),
      _ => AppResponse.InternalServerError()
    };

    context.Response.ContentType = "application/json";
    context.Response.StatusCode = result.StatusCode ?? 500;
    await result.ExecuteResultAsync(new ActionContext { HttpContext = context });
  }
}