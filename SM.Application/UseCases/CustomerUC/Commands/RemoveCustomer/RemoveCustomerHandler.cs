using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CustomerUC.Commands.RemoveCustomer;

public class RemoveCustomerHandler(
    ICustomerRepository customerRepository
) : IRequestHandler<RemoveCustomerCommand, Unit>
{
    public async Task<Unit> Handle(RemoveCustomerCommand cmd, CancellationToken ct)
    {
        var customer = await customerRepository.GetByIdAsync(cmd.Id, ct);
        if (customer == null)
        {
            throw new NotFoundException("Không tìm thấy khách hàng");
        }

        await customerRepository.DeleteAsync(customer, ct);
        return Unit.Value;
    }
}