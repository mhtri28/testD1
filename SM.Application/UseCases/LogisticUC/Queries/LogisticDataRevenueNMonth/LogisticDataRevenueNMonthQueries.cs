using MediatR;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenueNMonth
{
    public record LogisticDataRevenueNMonthQueries(int month) : IRequest<LogisticDataRevenueNMonthResult>;
}
