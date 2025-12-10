using SM.Core.Common;

namespace SM.Core.Entities;

public class Customer(string name, string? phone, string? email, string? address) : Base {
  public string Name { get; private set; } = name;
  public string? Phone { get; private set; } = phone;
  public string? Email { get; private set; } = email;
  public string? Address { get; private set; } = address;
  public DateTime CreatedAt { get; private set; } = TimeHelper.Now;

  public void Update(string name, string? phone, string? email, string? address) {
    Name = name;
    Phone = phone;
    Email = email;
    Address = address;
  }
}