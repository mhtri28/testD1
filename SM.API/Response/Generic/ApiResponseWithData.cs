namespace SM.API.Response.Generic;

public record ApiResponseWithData<T>(
  T? Data = default,
  string Message = "Request successful",
  int Status = 200
) : ApiResponse;