using MediatR;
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
        var customer = await customerRepository.AddAsync(
            new Customer(cmd.Name, cmd.Phone, cmd.Email, cmd.Address), ct);

        var mapper = new CustomerMapper();
        var customerDto = mapper.ToDto(customer);

        return new AddCustomerResult { Customer = customerDto };
    }
}