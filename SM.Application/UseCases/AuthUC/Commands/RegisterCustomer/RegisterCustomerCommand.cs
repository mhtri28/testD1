using MediatR;

namespace SM.Application.UseCases.AuthUC.Commands.RegisterCustomer;

public record RegisterCustomerCommand : IRequest<RegisterCustomerResult>
{
    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;

    // Customer info
    public string Name { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
}

public record RegisterCustomerResult(string Message);
