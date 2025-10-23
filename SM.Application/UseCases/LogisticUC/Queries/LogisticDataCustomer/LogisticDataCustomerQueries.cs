using MediatR;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer
{
    public record LogisticDataCustomerQueries(int month) : IRequest<LogisticDataCustomerResult>
    {

    }
}
