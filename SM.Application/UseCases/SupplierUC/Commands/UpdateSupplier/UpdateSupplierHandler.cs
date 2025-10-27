using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.SupplierUC.Commands.UpdateSupplier;

public class UpdateSupplierHandler(
    ISupplierRepository supplierRepository
) : IRequestHandler<UpdateSupplierCommand, Unit>
{
    public async Task<Unit> Handle(UpdateSupplierCommand cmd, CancellationToken ct)
    {
        var supplier = await supplierRepository.GetByIdAsync(cmd.Id, ct);
        if (supplier == null)
        {
            throw new NotFoundException("Không tìm thấy nhà cung cấp");
        }

        supplier.Update(cmd.Name, cmd.Phone, cmd.Email, cmd.Address);
        await supplierRepository.UpdateAsync(supplier, ct);

        return Unit.Value;
    }
}