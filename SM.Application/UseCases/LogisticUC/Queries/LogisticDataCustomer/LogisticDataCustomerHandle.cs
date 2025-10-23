using MediatR;
using SM.Core.Repositories;

namespace SM.Application.UseCases.LogisticUC.Queries.LogisticDataCustomer
{
    public class LogisticDataCustomerHandle : IRequestHandler<LogisticDataCustomerQueries, LogisticDataCustomerResult>
    {
        IOrderRepository _orderRepository;
        ICustomerRepository _customerRepository;

        public LogisticDataCustomerHandle(IOrderRepository orderRepository, ICustomerRepository customerRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }


        public async Task<LogisticDataCustomerResult> Handle(LogisticDataCustomerQueries request, CancellationToken cancellationToken)
        {
            var orderByMonth = await _orderRepository.GetOrderByMonth(request.month, cancellationToken);

            var countCustomerInMonth = orderByMonth
                                            .Select(odm => odm.CustomerId)
                                            .Distinct()
                                            .Count();



            return new LogisticDataCustomerResult($"{countCustomerInMonth}", null, null, null);
        }

    }
}
