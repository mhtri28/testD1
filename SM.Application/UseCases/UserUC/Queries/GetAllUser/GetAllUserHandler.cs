using MediatR;
using SM.Application.DTOs;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.UserUC.Queries.GetAllUser
{
    public class GetAllUserHandler : IRequestHandler<GetAllUserQuery, PageResultDto<GetAllUserResult>>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<PageResultDto<GetAllUserResult>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync();

            var totalUser = users.Count;

            if (!string.IsNullOrWhiteSpace(request.QueryName))
            {
                var queryNameLower = request.QueryName.ToLower();
                users = users
                    .Where(u => (u.FullName != null && u.FullName.ToLower().Contains(queryNameLower))
                             || (u.Username != null && u.Username.ToLower().Contains(queryNameLower)))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(request.QueryRole))
            {
                if (Enum.TryParse(typeof(Role), request.QueryRole, true, out var roleEnum))
                {
                    users = users.Where(u => u.Role == (Role)roleEnum).ToList();
                }
            }


            var result = users
                .Skip(request.PageNumber == 0 || request.PageSize == 0 ? 0 : (request.PageNumber - 1) * request.PageSize)
                .Take(request.PageNumber == 0 || request.PageSize == 0 ? totalUser : request.PageSize)
                .Select(u => new GetAllUserResult(
                u.Id,
                u.FullName ?? "",
                u.Username,
                u.Role.ToString(),
                u.CreatedAt
            )).ToList();

            return new PageResultDto<GetAllUserResult>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = totalUser,
                Items = result
            };
        }
    }
}
