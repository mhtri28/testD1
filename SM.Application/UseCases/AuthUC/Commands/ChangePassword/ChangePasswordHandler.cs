using MediatR;
using SM.Application.Service.Security;
using SM.Application.UseCases.AuthUC.Commands.ChangePassword;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CategoryUC.Commands.AddCategory;

public class ChangePasswordHandler(
  IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ICurrentUser currentUser
) : IRequestHandler<ChangePasswordCommand, bool>
{
    public async Task<bool> Handle(ChangePasswordCommand cmd, CancellationToken ct)
    {
        if (currentUser.Id == Guid.Empty)
        {
            throw new UnauthorizedAccessException("Người dùng chưa đăng nhập");
        }

    var user = await userRepository.GetByIdAsync(currentUser.Id, ct);

        if (user == null)
        {
            throw new KeyNotFoundException("Không tìm thấy người dùng");
        }
        var isOldPasswordValid = passwordHasher.VerifyPassword(cmd.OldPassword, user.Password);
        if (!isOldPasswordValid)
        {
            throw new ArgumentException("Mật khẩu cũ không chính xác");
        }

        var newHashedPassword = passwordHasher.HashPassword(cmd.NewPassword);

        user.UpdatePassword(newHashedPassword);

        await userRepository.UpdateAsync(user, ct);
        return true;
    }
}