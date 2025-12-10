using SM.Core.Entities;

namespace SM.Core.Repositories;

public interface ICustomerRepository : IRepository<Customer> {
    Task<bool> IsEmailExistsAsync(string email, Guid? excludeCustomerId = null, CancellationToken ct = default);
    Task<bool> IsPhoneExistsAsync(string phone, Guid? excludeCustomerId = null, CancellationToken ct = default);
}