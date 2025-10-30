namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer
{
    public record LogisticDataCustomerResult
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
