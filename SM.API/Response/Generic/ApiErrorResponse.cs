namespace SM.API.Response.Generic;

public record ApiErrorResponse(
  string Error,
  int Status,
  object? Details = null
);