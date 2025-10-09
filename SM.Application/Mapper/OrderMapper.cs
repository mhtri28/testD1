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

  private static string MapTotalPrice(decimal totalPrice) {
    return totalPrice.ToString("N0");
  }

  private static List<OrderItemDto> MapItems(List<OrderItem> items) {
    var itemMapper = new OrderItemMapper();
    return items.Select(item => itemMapper.ToDto(item)).ToList();
  }
}