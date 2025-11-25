using MediatR;

namespace SM.Application.UseCases.CustomerUC.Commands.RemoveCustomer;

public record RemoveCustomerCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
}