namespace SM.Application.Service;

public interface ITransactionManager {
  Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> operation, CancellationToken ct = default);
  Task ExecuteInTransactionAsync(Func<Task> operation, CancellationToken ct = default);
}
