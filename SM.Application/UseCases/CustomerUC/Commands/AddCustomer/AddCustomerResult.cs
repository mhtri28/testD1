using SM.Application.DTOs;

namespace SM.Application.UseCases.CustomerUC.Commands.AddCustomer;

public record AddCustomerResult
{
    public required CustomerDto Customer { get; init; }
}