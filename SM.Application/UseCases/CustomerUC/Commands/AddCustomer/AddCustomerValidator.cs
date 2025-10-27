using FluentValidation;

namespace SM.Application.UseCases.CustomerUC.Commands.AddCustomer;

public class AddCustomerValidator : AbstractValidator<AddCustomerCommand>
{
    public AddCustomerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Phone)
            .MaximumLength(20)
            .When(x => x.Phone is not null);

        RuleFor(x => x.Email)
            .EmailAddress()
            .MaximumLength(100)
            .When(x => x.Email is not null);

        RuleFor(x => x.Address)
            .MaximumLength(200)
            .When(x => x.Address is not null);
    }
}