using MediatR;

namespace SM.Application.UseCases.CustomerUC.Commands.AddCustomer;

public record AddCustomerCommand : IRequest<AddCustomerResult>
{
    public string Name { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
}