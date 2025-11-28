using FluentValidation;
using SM.Core.Enums;

namespace SM.Application.UseCases.UserUC.Queries.GetAllUser
{
    public class GetAllUserValidator : AbstractValidator<GetAllUserQuery>
    {
        public GetAllUserValidator()
        {
            // Validate PageNumber
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PageNumber phải >= 0");

            // Validate PageSize
            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PageSize phải >= 0");

            // Validate QueryName (allow empty)
            RuleFor(x => x.QueryName)
                .MaximumLength(100)
                .WithMessage("QueryName không được quá 100 ký tự");

            // Validate Role (only allow Admin, Staff, Customer)
            RuleFor(x => x.QueryRole)
                .Must(BeValidRole)
                .WithMessage("Role phải là: Admin, Staff hoặc Customer")
                .When(x => !string.IsNullOrWhiteSpace(x.QueryRole));
        }

        private bool BeValidRole(string role)
        {
            return Enum.TryParse(typeof(Role), role, true, out _);
        }
    }
}
