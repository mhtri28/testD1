using FluentValidation;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.UserUC.Commands.UpdateUser
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserCommand>
    {

        private readonly IUserRepository userRepository;
        public UpdateUserValidator(IUserRepository _userRepository)
        {
            userRepository = _userRepository;
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Cung cap Guid")
                .MustAsync(async (userId, ct) =>
                {
                    var user = await userRepository.GetByIdAsync(userId);
                    return user != null;
                }).WithMessage("GUID khoong ton tai");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Mật khẩu không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài mât khẩu tối thiểu là  8")
                .When(x => x.Password != null);
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Tên người dùng không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài tên người dùng tối thiểu là  8")
                .When(x => x.FullName != null);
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
                .WithMessage("Role chỉ được chọn: Admin hoặc Staff")
                .When(x => x.Role != null);

        }
    }
}
