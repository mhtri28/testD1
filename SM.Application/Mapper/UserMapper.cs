using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class UserMapper {
  public partial UserDto ToDto(User user);

  private static string MapRole(Role role) {
    return role.ToString();
  }
}