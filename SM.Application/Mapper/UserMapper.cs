using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class UserMapper
{
  [MapperIgnoreSource(nameof(User.Password))]
  public partial UserDto ToDto(User user);

  public UserDto ToDto(User user, Customer? customer)
  {
    var userDto = ToDto(user);

    if (customer != null)
    {
      return new UserDto
      {
        Id = userDto.Id,
        Username = userDto.Username,
        FullName = userDto.FullName,
        Role = userDto.Role,
        Phone = customer.Phone,
        Email = customer.Email,
        Address = customer.Address,
        CreatedAt = userDto.CreatedAt
      };
    }

    return userDto;
  }

  private static string MapRole(Role role)
  {
    return role.ToString();
  }
}