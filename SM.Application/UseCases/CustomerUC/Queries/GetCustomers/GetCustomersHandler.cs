using System.Linq.Expressions;
using MediatR;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Application.Mapper;

namespace SM.Application.UseCases.CustomerUC.Queries.GetCustomers;

public class GetCustomersHandler(
    ICustomerRepository customerRepository
) : IRequestHandler<GetCustomersCommand, GetCustomersResult>
{
    public async Task<GetCustomersResult> Handle(GetCustomersCommand query, CancellationToken ct)
    {
        Expression<Func<Customer, bool>> criteria =
            x => string.IsNullOrEmpty(query.Search) ||
                 x.Name.Contains(query.Search) ||
                 (x.Phone != null && x.Phone.Contains(query.Search)) ||
                 (x.Email != null && x.Email.Contains(query.Search)) ||
                 (x.Address != null && x.Address.Contains(query.Search));

        var customers = await customerRepository.GetByCriteriaAsync(criteria, query.Page, query.PageSize, ct);
        var mapper = new CustomerMapper();
        var customerDtos = customers
            .Select(mapper.ToDto).ToList();

        var total = await customerRepository.CountAsync(criteria, ct);

        return new GetCustomersResult
        {
            Customers = customerDtos,
            Total = total
        };
    }
}