namespace SM.API.Response.Generic;

public record ApiResponseWithDataList<T>(
  int Status,
  string Message,
  IEnumerable<T> Data,
  PaginationMeta Meta
) : ApiResponseWithData<IEnumerable<T>>(Status, Message, Data);