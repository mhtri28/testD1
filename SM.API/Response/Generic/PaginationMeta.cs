namespace SM.API.Response.Generic;

public record PaginationMeta(
  int Page,
  int PageSize,
  int Total,
  int TotalPage
);