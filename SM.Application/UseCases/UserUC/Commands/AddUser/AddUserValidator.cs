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
                .MinimumLength(6).WithMessage("Chiều dài tên tài khoản tối thiểu là  6")
                .MustAsync(BeUniqueUsername).WithMessage("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.");
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Tên người dùng không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài tên người dùng tối thiểu là  8");
            // Validate Role (only allow Admin, Staff, Customer)
            RuleFor(x => x.Role)
                .Must(BeValidRole)
                .WithMessage("Role phải là: Admin, Staff hoặc Customer")
                .When(x => !string.IsNullOrWhiteSpace(x.Role));

        }

        private async Task<bool> BeUniqueUsername(string username, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUsernameAsync(username);
            return user is not null ? false : true;
        }

        private bool BeValidRole(string role)
        {
            return Enum.TryParse(typeof(Role), role, true, out _);
        }

    }
}
