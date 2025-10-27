using SM.Application.DTOs;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSupplier;

public record GetSupplierResult
{
    public required SupplierDto Supplier { get; init; }
}