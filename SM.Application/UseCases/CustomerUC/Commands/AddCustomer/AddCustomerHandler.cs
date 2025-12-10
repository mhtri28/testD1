using MediatR;
using SM.Application.Exceptions;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Application.Mapper;

namespace SM.Application.UseCases.CustomerUC.Commands.AddCustomer;

public class AddCustomerHandler(
    ICustomerRepository customerRepository
) : IRequestHandler<AddCustomerCommand, AddCustomerResult>
{
    public async Task<AddCustomerResult> Handle(AddCustomerCommand cmd, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(cmd.Email))
        {
            var emailExists = await customerRepository.IsEmailExistsAsync(cmd.Email, null, ct);
            if (emailExists)
            {
                throw new BadRequestException("Email đã được sử dụng bởi khách hàng khác");
            }
        }

        if (!string.IsNullOrWhiteSpace(cmd.Phone))
        {
            var phoneExists = await customerRepository.IsPhoneExistsAsync(cmd.Phone, null, ct);
            if (phoneExists)
            {
                throw new BadRequestException("Số điện thoại đã được sử dụng bởi khách hàng khác");
            }
        }

        var customer = await customerRepository.AddAsync(
            new Customer(cmd.Name, cmd.Phone, cmd.Email, cmd.Address), ct);

        var mapper = new CustomerMapper();
        var customerDto = mapper.ToDto(customer);

        return new AddCustomerResult { Customer = customerDto };
    }
}