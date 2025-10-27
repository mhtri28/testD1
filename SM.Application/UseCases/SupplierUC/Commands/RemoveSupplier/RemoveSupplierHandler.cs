using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.SupplierUC.Commands.RemoveSupplier;

public class RemoveSupplierHandler(
    ISupplierRepository supplierRepository
) : IRequestHandler<RemoveSupplierCommand, Unit>
{
    public async Task<Unit> Handle(RemoveSupplierCommand cmd, CancellationToken ct)
    {
        var supplier = await supplierRepository.GetByIdAsync(cmd.Id, ct);
        if (supplier == null)
        {
            throw new NotFoundException("Không tìm thấy nhà cung cấp");
        }

        await supplierRepository.DeleteAsync(supplier, ct);
        return Unit.Value;
    }
}