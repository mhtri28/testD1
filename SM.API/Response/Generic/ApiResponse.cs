namespace SM.API.Response.Generic;

public record ApiResponse(
  int Status = 200,
  string Message = "Request successful"
);