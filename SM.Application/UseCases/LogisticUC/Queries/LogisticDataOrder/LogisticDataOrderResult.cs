namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataOrder
{
    public record LogisticDataOrderResult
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
