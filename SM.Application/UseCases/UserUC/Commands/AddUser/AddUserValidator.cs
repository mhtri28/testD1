using FluentValidation;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.UserUC.Commands.AddUser
{
    public class AddUserValidator : AbstractValidator<AddUserCommand>
    {

        private readonly IUserRepository _userRepository;
        public AddUserValidator(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Tên tài khoản không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài tên tài khoản tối thiểu là  8")
                .MustAsync(BeUniqueUsername).WithMessage("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Mật khẩu không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài mât khẩu tối thiểu là  8");
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Tên người dùng không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài tên người dùng tối thiểu là  8");
            RuleFor(x => x.Role)
                .Must(roleStr =>
                        {
                            if (string.IsNullOrWhiteSpace(roleStr)) return false;

                            // Thử parse sang enum
                            if (!Enum.TryParse<Role>(roleStr, true, out var parsedRole))
                                return false;

                            // Danh sách role hợp lệ
                            var validRoles = new[] { Role.Admin, Role.Staff };

                            return validRoles.Contains(parsedRole);
                        })
                .WithMessage("Role chỉ được chọn: Admin hoặc Staff");

        }

        private async Task<bool> BeUniqueUsername(string username, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            return user is not null ? false : true;
        }

    }
}
