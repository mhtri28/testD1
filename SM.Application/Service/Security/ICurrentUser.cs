using SM.Core.Enums;

namespace SM.Application.Service.Security;

public interface ICurrentUser {
  Guid Id { get; }
  string Username { get; }
  string? FullName { get; }
  Role Role { get; }
}