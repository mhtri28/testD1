using MediatR;
using SM.Application.Exceptions;
using SM.Application.Service.Security;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Commands.UpdateProfile;

public class UpdateProfileHandler(
    ICustomerRepository customerRepository,
    ICurrentUser currentUser,
    IUserRepository userRepository
) : IRequestHandler<UpdateProfileCommand, bool>
{
    public async Task<bool> Handle(UpdateProfileCommand cmd, CancellationToken ct)
    {
        if (currentUser.Id == Guid.Empty)
        {
            throw new UnauthorizedException("Người dùng chưa đăng nhập");
        }

        var customer = await customerRepository.GetByIdAsync(currentUser.Id, ct);
        var user = await userRepository.GetByIdAsync(currentUser.Id, ct);

        if (customer == null || user == null)
        {
            throw new NotFoundException("Không tìm thấy khách hàng");
        }
        customer.Update(cmd.FullName, cmd.Phone, cmd.Email, cmd.Address);
        user.UpdateFullName(cmd.FullName);
        await customerRepository.UpdateAsync(customer, ct);

        return true;
    }
}
