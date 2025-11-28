using MediatR;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrderStatus
{
    public record LogisticDataOrderStatusQueries(int month, int year) : IRequest<List<LogisticDataOrderStatusResult>>
    {

    }




}


