using MediatR;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSuppliers;

public record GetSuppliersCommand : IRequest<GetSuppliersResult>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? PhoneNumber { get; init; }
    public string? Email { get; init; }
    public string Search { get; init; } = string.Empty;
}