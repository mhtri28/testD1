using MediatR;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomer;

public class GetCustomerCommand : IRequest<GetCustomerResult>
{
    public Guid Id { get; init; }
}