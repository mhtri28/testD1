namespace SM.API.Response.Generic;

public record ApiResponseWithDataList<T>(
  PaginationMeta Meta,
  IEnumerable<T>? Data,
  string Message = "Request successful",
  int Status = 200
) : ApiResponseWithData<IEnumerable<T>>;