using System.Collections.Generic;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenueNMonth
{
    public record LogisticDataRevenueNMonthResult(List<RevenueMonthData> Data);

    public record RevenueMonthData(string Name, int Revenue);
}
