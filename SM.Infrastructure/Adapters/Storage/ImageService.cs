using SM.Application.Service.Storage;

namespace SM.Infrastructure.Adapters.Storage;

public class ImageService : IImageService {
  private const string WebRootFolder = "wwwroot";
  private const string ProductImagesFolder = "products";

  public async Task<string> SaveAsync(Stream stream, string extension, CancellationToken ct = default) {
    var fileName = $"{Guid.NewGuid()}{extension}";
    var folderPath = Path.Combine(WebRootFolder, ProductImagesFolder);

    if (!Directory.Exists(folderPath)) {
      Directory.CreateDirectory(folderPath);
    }

    var filePath = Path.Combine(folderPath, fileName);
    await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
    await stream.CopyToAsync(fileStream, ct);
    return $"{ProductImagesFolder}/{fileName}";
  }

  public Task DeleteAsync(string url, CancellationToken ct = default) {
    var relativePath = url.Replace("/", Path.DirectorySeparatorChar.ToString())
      .TrimStart(Path.DirectorySeparatorChar);
    var fullPath = Path.Combine(WebRootFolder, relativePath);

    if (File.Exists(fullPath)) {
      File.Delete(fullPath);
    }

    return Task.CompletedTask;
  }
}