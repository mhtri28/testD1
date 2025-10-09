using System.Security.Claims;
using SM.Application.Service.Security;
using SM.Core.Enums;

namespace SM.API.Extensions.HttpContext.Implements;

public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser {
  private readonly ClaimsPrincipal? _user = httpContextAccessor.HttpContext?.User;

  public Guid Id => Guid.TryParse(_user?.FindFirst("Id")?.Value, out var id) ? id : Guid.Empty;
  public string Username => _user?.FindFirst("Username")?.Value ?? string.Empty;
  public string? FullName => _user?.FindFirst("FullName")?.Value;
  public Role Role => Enum.TryParse<Role>(_user?.FindFirst("Role")?.Value, out var role) ? role : Role.Staff;
}