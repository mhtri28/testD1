using Microsoft.EntityFrameworkCore;
using SM.Core.Entities;
using SM.Core.Repositories;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : EfRepository<Customer>(db), ICustomerRepository {
    public async Task<bool> IsEmailExistsAsync(string email, Guid? excludeCustomerId = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var normalizedEmail = email.Trim().ToLower();
        
        return await Set
            .AsNoTracking()
            .AnyAsync(c => 
                c.Email != null && 
                c.Email.ToLower() == normalizedEmail && 
                (!excludeCustomerId.HasValue || c.Id != excludeCustomerId.Value), 
                ct);
    }

    public async Task<bool> IsPhoneExistsAsync(string phone, Guid? excludeCustomerId = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;

        var normalizedPhone = phone.Trim();
        
        return await Set
            .AsNoTracking()
            .AnyAsync(c => 
                c.Phone != null && 
                c.Phone == normalizedPhone && 
                (!excludeCustomerId.HasValue || c.Id != excludeCustomerId.Value), 
                ct);
    }
}