using SM.Application.DTOs;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomers;

public class GetCustomersResult
{
    public required List<CustomerDto> Customers { get; init; }
    public required int Total { get; init; }
}