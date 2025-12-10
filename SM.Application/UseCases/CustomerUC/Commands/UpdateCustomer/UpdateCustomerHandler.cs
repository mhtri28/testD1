using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.CustomerUC.Commands.UpdateCustomer;

public class UpdateCustomerHandler(
    ICustomerRepository customerRepository
) : IRequestHandler<UpdateCustomerCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCustomerCommand cmd, CancellationToken ct)
    {
        var customer = await customerRepository.GetByIdAsync(cmd.Id, ct);
        if (customer == null)
        {
            throw new NotFoundException("Không tìm thấy khách hàng");
        }

        if (!string.IsNullOrWhiteSpace(cmd.Email))
        {
            var emailExists = await customerRepository.IsEmailExistsAsync(cmd.Email, cmd.Id, ct);
            if (emailExists)
            {
                throw new BadRequestException("Email đã được sử dụng bởi khách hàng khác");
            }
        }

        if (!string.IsNullOrWhiteSpace(cmd.Phone))
        {
            var phoneExists = await customerRepository.IsPhoneExistsAsync(cmd.Phone, cmd.Id, ct);
            if (phoneExists)
            {
                throw new BadRequestException("Số điện thoại đã được sử dụng bởi khách hàng khác");
            }
        }

        customer.Update(cmd.Name, cmd.Phone, cmd.Email, cmd.Address);
        await customerRepository.UpdateAsync(customer, ct);

        return Unit.Value;
    }
}