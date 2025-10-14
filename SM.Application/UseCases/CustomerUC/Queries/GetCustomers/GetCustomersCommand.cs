using MediatR;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomers;

public class GetCustomersCommand : IRequest<GetCustomersResult>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
}