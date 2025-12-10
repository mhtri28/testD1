using SM.Core.Common;
using SM.Core.Enums;

namespace SM.Core.Entities;

public class User(string username, string password, string? fullName, Role role = Role.Staff) : Base {
  public string Username { get; private set; } = username;
  public string Password { get; private set; } = password;
  public string? FullName { get; private set; } = fullName;
  public Role Role { get; private set; } = role;
  public DateTime CreatedAt { get; private set; } = TimeHelper.Now;

  public void UpdateFullName(string? fullName) {
    FullName = fullName;
  }

  public void UpdateRole(Role role) {
    Role = role;
  }

  public void UpdatePassword(string passwordHashed) {
    Password = passwordHashed;
  }
}