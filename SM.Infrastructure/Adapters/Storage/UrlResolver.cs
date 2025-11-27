using Microsoft.AspNetCore.Http;
using SM.Application.Service.Storage;

namespace SM.Infrastructure.Adapters.Storage;

public class UrlResolver(IHttpContextAccessor httpContextAccessor) : IUrlResolver {
  public string Resolve(string path) {
    if (string.IsNullOrWhiteSpace(path)) {
      return string.Empty;
    }

    if (Uri.IsWellFormedUriString(path, UriKind.Absolute)) {
      return path;
    }

    var httpContext = httpContextAccessor.HttpContext;
    if (httpContext == null) {
      throw new InvalidOperationException("HttpContext is not available");
    }

    var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
    return $"{baseUrl}{(path.StartsWith("/") ? path : "/" + path)}";
  }
}