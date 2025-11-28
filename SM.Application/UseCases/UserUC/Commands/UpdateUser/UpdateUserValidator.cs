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
                .NotEmpty().WithMessage("Guid là bắt buộc")
                .MustAsync(async (userId, ct) =>
                {
                    var user = await userRepository.GetByIdAsync(userId);
                    return user != null;
                }).WithMessage("GUID khoong ton tai");
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Tên người dùng không được bỏ trống")
                .MinimumLength(8).WithMessage("Chiều dài tên người dùng tối thiểu là 8")
                .When(x => x.FullName != null);
            RuleFor(x => x.Role)
              .Must(BeValidRole)
              .WithMessage("Role phải là: Admin, Staff hoặc Customer")
              .When(x => !string.IsNullOrWhiteSpace(x.Role));

        }

        private bool BeValidRole(string role)
        {
            return Enum.TryParse(typeof(Role), role, true, out _);
        }
    }
}
