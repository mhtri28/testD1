using SM.Application.DTOs;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomer;

public class GetCustomerResult
{
    public required CustomerDto Customer { get; init; }
}