namespace SM.API.Response.Generic;

public record ApiResponseWithData<T>(
  int Status,
  string Message,
  T? Data = default
) : ApiResponse(Status, Message);