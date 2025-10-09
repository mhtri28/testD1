using Microsoft.AspNetCore.Mvc;
using SM.Application.DTOs;

namespace SM.API.Response;

public static class AppResponse {
  private static ObjectResult Build(int status, object payload) {
    return new ObjectResult(payload) { StatusCode = status };
  }

  public static ObjectResult Ok<T>(T data, string message = "Request successful") where T : Dto {
    return Build(200, new { Status = 200, Message = message, Data = data });
  }

  public static ObjectResult OkNoData(string message = "Thao tác thành công") {
    return Build(200, new { Status = 200, Message = message });
  }


  public static ObjectResult OkList<T>(
    IEnumerable<T> data,
    int page,
    int pageSize,
    int total,
    string message = "Request successful"
  ) where T : Dto {
    var totalPage = (int)Math.Ceiling(total / (double)pageSize);

    return Build(200, new {
      Status = 200,
      Message = message,
      Data = data,
      Meta = new {
        Page = page,
        PageSize = pageSize,
        Total = total,
        TotalPage = totalPage
      }
    });
  }

  public static ObjectResult OkToken(
    string accessToken,
    string? refreshToken = null,
    DateTime? expiresAt = null,
    string message = "Authentication successful"
  ) {
    return Build(200, new {
      Status = 200,
      Message = message,
      Data = new {
        AccessToken = accessToken,
        RefreshToken = refreshToken,
        ExpiresAt = expiresAt
      }
    });
  }

  public static ObjectResult BadRequest(string error = "Bad request") {
    return Build(400, new { Status = 400, Error = error });
  }

  public static ObjectResult Unauthorized(string error = "Unauthorized") {
    return Build(401, new { Status = 401, Error = error });
  }

  public static ObjectResult Forbidden(string error = "Forbidden") {
    return Build(403, new { Status = 403, Error = error });
  }

  public static ObjectResult NotFound(string error = "Resource not found") {
    return Build(404, new { Status = 404, Error = error });
  }

  public static ObjectResult Conflict(string error = "Conflict") {
    return Build(409, new { Status = 409, Error = error });
  }

  public static ObjectResult UnprocessableEntity(
    string error = "Validation failed",
    object? details = null
  ) {
    return Build(422, new { Status = 422, Error = error, Details = details });
  }

  public static ObjectResult InternalServerError(string error = "Internal server error") {
    return Build(500, new { Status = 500, Error = error });
  }
}