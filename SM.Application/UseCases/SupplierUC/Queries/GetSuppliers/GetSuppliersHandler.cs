using System.Linq.Expressions;
using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSuppliers;

public class GetSuppliersHandler(
    ISupplierRepository supplierRepository
) : IRequestHandler<GetSuppliersCommand, GetSuppliersResult>
{
    public async Task<GetSuppliersResult> Handle(GetSuppliersCommand cmd, CancellationToken ct)
    {
        Expression<Func<Supplier, bool>> criteria =
            x => (string.IsNullOrEmpty(cmd.Search) || x.Name.Contains(cmd.Search))
            && (string.IsNullOrEmpty(cmd.Email) || x.Email.Contains(cmd.Email))
            && (string.IsNullOrEmpty(cmd.PhoneNumber) || x.Phone.Contains(cmd.PhoneNumber));

        var suppliers = await supplierRepository.GetByCriteriaAsync(criteria, cmd.Page, cmd.PageSize, ct);

        var mapper = new SupplierMapper();
        var supplierDtos = suppliers
            .Select(supplier => mapper.ToDto(supplier))
            .ToList();

        var total = await supplierRepository.CountAsync(criteria, ct);

        return new GetSuppliersResult
        {
            Suppliers = supplierDtos,
            Total = total
        };
    }
}