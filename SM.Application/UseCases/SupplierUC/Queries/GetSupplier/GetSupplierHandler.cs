using MediatR;
using SM.Application.DTOs;
using SM.Application.Exceptions;
using SM.Core.Repositories;
using SM.Application.Mapper;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSupplier;

public class GetSupplierHandler(
    ISupplierRepository supplierRepository
) : IRequestHandler<GetSupplierCommand, GetSupplierResult>
{
    public async Task<GetSupplierResult> Handle(GetSupplierCommand query, CancellationToken ct)
    {
        var supplier = await supplierRepository.GetByIdAsync(query.Id, ct);
        if (supplier == null)
        {
            throw new NotFoundException($"Không tìm thấy nhà cung cấp với Id: {query.Id}");
        }

        var mapper = new SupplierMapper();
        var supplierDto = mapper.ToDto(supplier);

        return new GetSupplierResult { Supplier = supplierDto };
    }
}