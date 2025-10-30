namespace SM.Application.Service.Storage;

public interface IImageService {
  public Task<string> SaveAsync(Stream stream, string extension, CancellationToken ct = default);
  public Task DeleteAsync(string url, CancellationToken ct = default);
}