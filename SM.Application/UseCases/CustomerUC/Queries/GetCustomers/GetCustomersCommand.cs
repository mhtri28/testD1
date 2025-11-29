using MediatR;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomers;

public record GetCustomersCommand : IRequest<GetCustomersResult>
{
    public string SearchTerm { get; init; } = string.Empty;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}