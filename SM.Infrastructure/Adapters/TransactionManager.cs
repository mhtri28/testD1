using Microsoft.EntityFrameworkCore;
using SM.Application.Service;
using SM.Infrastructure.Database;

namespace SM.Infrastructure.Adapters;

public class TransactionManager(AppDbContext dbContext) : ITransactionManager {
  public async Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, CancellationToken ct = default) {
    await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
    
    try {
      var result = await operation();
      await transaction.CommitAsync(ct);
      return result;
    } catch {
      await transaction.RollbackAsync(ct);
      throw;
    }
  }

  public async Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken ct = default) {
    await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
    
    try {
      await operation();
      await transaction.CommitAsync(ct);
    } catch {
      await transaction.RollbackAsync(ct);
      throw;
    }
  }
}
