using MediatR;
using SM.Application.Mapper;
using SM.Application.Service.Security;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Queries.GetProfile;

public class GetProfileHandler(
  IUserRepository userRepository,
  ICustomerRepository customerRepository,
  ICurrentUser currentUser
) : IRequestHandler<GetProfileQuery, GetProfileResult>
{
    public async Task<GetProfileResult> Handle(GetProfileQuery cmd, CancellationToken ct)
    {
        if (currentUser.Id == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Người dùng chưa đăng nhập");
        }
        var user = await userRepository.GetByIdAsync(currentUser.Id, ct) ?? throw new KeyNotFoundException("Không tìm thấy người dùng");
        var customer = await customerRepository.GetByIdAsync(currentUser.Id, ct);

        return new GetProfileResult
        {
            User = new UserMapper().ToDto(user, customer)
        };
    }
}