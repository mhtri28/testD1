using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class OrderMapper {
  public partial OrderDto ToDto(Order order);

  private static string MapOrderStatus(OrderStatus status) {
    return status.ToString();
  }
}