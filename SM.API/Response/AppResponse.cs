using Microsoft.AspNetCore.Mvc;
using SM.API.Response.Generic;
using SM.Application.UseCases.AuthUC.Commands.Login.Token;

namespace SM.API.Response;

public static class AppResponse
{
  private static ObjectResult Build(int status, object payload)
  {
    return new ObjectResult(payload) { StatusCode = status };
  }

  public static ObjectResult Ok<T>(T data, string message = "Thao tác thành công")
  {
    return Build(200, new ApiResponseWithData<T>(200, message, data));
  }

  public static ObjectResult OkNoData(string message = "Thao tác thành công")
  {
    return Build(200, new { Status = 200, Message = message });
  }

  public static ObjectResult OkNoData()
  {
    return Build(204, new ApiResponse(204, "Thao tác thành công"));
  }

  public static ObjectResult OkList<T>(
    IEnumerable<T> data,
    int page,
    int pageSize,
    int total,
    string message = "Request successful"
  )
  {
    return Build(200, new ApiResponseWithDataList<T>(
      200,
      message,
      data,
      new PaginationMeta(page, pageSize, total, (int)Math.Ceiling(total / (double)pageSize))
    ));
  }

  public static ObjectResult OkToken(
    TokenResult accessToken,
    TokenResult refreshToken,
    object role,
    string message = "Đăng nhập thành công"
  )
  {
    return Build(200, new ApiResponseWithData<TokenDto>(
      200,
      message,
      new TokenDto(accessToken, refreshToken, (dynamic)role)
    ));
  }

  public static ObjectResult BadRequest(string error = "Bad request")
  {
    return Build(400, new ApiErrorResponse(error, 400));
  }

  public static ObjectResult Unauthorized(string error = "Unauthorized")
  {
    return Build(401, new ApiErrorResponse(error, 401));
  }

  public static ObjectResult Forbidden(string error = "Forbidden")
  {
    return Build(403, new ApiErrorResponse(error, 403));
  }

  public static ObjectResult NotFound(string error = "Resource not found")
  {
    return Build(404, new ApiErrorResponse(error, 404));
  }

  public static ObjectResult Conflict(string error = "Conflict")
  {
    return Build(409, new ApiErrorResponse(error, 409));
  }

  public static ObjectResult UnprocessableEntity(
    string error = "Validation failed",
    object? details = null
  )
  {
    return Build(422, new ApiErrorResponse(error, 422, details));
  }

  public static ObjectResult InternalServerError(string error = "Internal server error")
  {
    return Build(500, new ApiErrorResponse(error, 500));
  }
}