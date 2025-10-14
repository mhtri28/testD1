using SM.Application.DTOs;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSuppliers;

public record GetSuppliersResult
{
    public List<SupplierDto> Suppliers { get; init; } = [];
    public int Total { get; init; }
}