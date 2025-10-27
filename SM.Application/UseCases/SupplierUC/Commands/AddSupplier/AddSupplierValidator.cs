using FluentValidation;

namespace SM.Application.UseCases.SupplierUC.Commands.AddSupplier;

public class AddSupplierValidator : AbstractValidator<AddSupplierCommand>
{
    public AddSupplierValidator()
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