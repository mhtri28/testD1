using MediatR;

namespace SM.Application.UseCases.CustomerUC.Commands.UpdateCustomer;

public record UpdateCustomerCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
}