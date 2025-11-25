using MediatR;
using SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenue;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenue
{
	public record LogisticDataRevenueQueries(int month) : IRequest<LogisticDataRevenueResult>
	{

	}
}


