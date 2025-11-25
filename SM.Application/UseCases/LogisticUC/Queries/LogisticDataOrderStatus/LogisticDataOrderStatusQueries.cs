using MediatR;
using System.Collections.Generic;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrderStatus
{
	public record LogisticDataOrderStatusQueries(int month) : IRequest<List<LogisticDataOrderStatusResult>>
	{

	}
}


