namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataRevenue
{
	public record LogisticDataRevenueResult
	(
		string Total,
		string? Change,
		string? ChangeType,
		List<DetailDataLogistic>? DetailData
	);

	public record DetailDataLogistic(
		string Name,
		int Value
	);
}


