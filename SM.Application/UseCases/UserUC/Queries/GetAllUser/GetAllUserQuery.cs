using MediatR;
using SM.Application.DTOs;

namespace SM.Application.UseCases.UserUC.Queries.GetAllUser
{
    public record GetAllUserQuery(int PageNumber = 0, int PageSize = 0, string QueryName = "", string QueryRole = "") : IRequest<PageResultDto<GetAllUserResult>>;
}
