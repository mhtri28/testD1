using FluentValidation;
using System.Text.RegularExpressions;

namespace SM.Application.UseCases.AuthUC.Commands.ChangePassword;

public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.OldPassword)
            .NotEmpty().WithMessage("Mật khẩu cũ không được để trống");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Mật khẩu mới không được để trống")
            .MinimumLength(8).WithMessage("Mật khẩu mới phải có ít nhất 8 ký tự")
            .MaximumLength(32).WithMessage("Mật khẩu mới chỉ được tối đa 32 ký tự")
            .Must(ContainUppercase).WithMessage("Mật khẩu mới phải chứa ít nhất 1 chữ hoa")
            .Must(ContainLowercase).WithMessage("Mật khẩu mới phải chứa ít nhất 1 chữ thường")
            .Must(ContainDigit).WithMessage("Mật khẩu mới phải chứa ít nhất 1 chữ số")
            .Must(ContainSpecialCharacter).WithMessage("Mật khẩu mới phải chứa ít nhất 1 ký tự đặc biệt");
    }

    private bool ContainUppercase(string password) =>
        Regex.IsMatch(password, "[A-Z]");

    private bool ContainLowercase(string password) =>
        Regex.IsMatch(password, "[a-z]");

    private bool ContainDigit(string password) =>
        Regex.IsMatch(password, "[0-9]");

    private bool ContainSpecialCharacter(string password) =>
        Regex.IsMatch(password, "[^a-zA-Z0-9]");
}
