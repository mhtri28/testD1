using MediatR;
using SM.Application.DTOs;
using SM.Application.Exceptions;
using SM.Core.Repositories;
using SM.Application.Mapper;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomer;

public class GetCustomerHandler(
    ICustomerRepository customerRepository
) : IRequestHandler<GetCustomerCommand, GetCustomerResult>
{
    public async Task<GetCustomerResult> Handle(GetCustomerCommand query, CancellationToken ct)
    {
        var customer = await customerRepository.GetByIdAsync(query.Id, ct);
        if (customer == null)
        {
            throw new NotFoundException("Không tìm thấy khách hàng");
        }

        var mapper = new CustomerMapper();
        var customerDto = mapper.ToDto(customer);

        return new GetCustomerResult { Customer = customerDto };
    }
}