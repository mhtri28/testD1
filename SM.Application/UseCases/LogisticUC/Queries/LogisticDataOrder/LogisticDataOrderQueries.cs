using MediatR;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrder
{
    public record LogisticDataOrderQueries(int month) : IRequest<LogisticDataOrderResult>
    {

    }
}
