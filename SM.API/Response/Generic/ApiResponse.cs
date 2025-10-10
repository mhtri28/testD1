namespace SM.API.Response.Generic;

public record ApiResponse(
  string Message = "Request successful",
  int Status = 200
);