using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.SupplierUC.Commands.AddSupplier;

public class AddSupplierHandler(
    ISupplierRepository supplierRepository
) : IRequestHandler<AddSupplierCommand, AddSupplierResult>
{
    public async Task<AddSupplierResult> Handle(AddSupplierCommand cmd, CancellationToken ct)
    {
        var supplier = await supplierRepository.AddAsync(
            new Supplier(cmd.Name, cmd.Phone, cmd.Email, cmd.Address), ct);

        var mapper = new SupplierMapper();
        var supplierDto = mapper.ToDto(supplier);

        return new AddSupplierResult { Supplier = supplierDto };
    }
}