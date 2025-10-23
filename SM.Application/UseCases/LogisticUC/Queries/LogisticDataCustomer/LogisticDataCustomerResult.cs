namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer
{
    public record LogisticDataCustomerResult
    (
        string Total,
        string? Change,
        string? ChangeType,
        List<DetailData>? DetailData
    );

    public record DetailData(
        string Name,
        int Value
    );
}
