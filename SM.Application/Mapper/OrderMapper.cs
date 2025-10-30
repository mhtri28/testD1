using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class OrderMapper {
  [MapProperty(nameof(Order.Customer), nameof(OrderDto.CustomerName), Use = nameof(MapCustomerName))]
  [MapProperty(nameof(Order.Promotion), nameof(OrderDto.PromoCode), Use = nameof(MapPromoCode))]
  [MapperIgnoreSource(nameof(Order.User))]
  public partial OrderDto ToDto(Order order);

  private static string MapOrderStatus(OrderStatus status) {
    return status.ToString();
  }

  private static string MapTotalPrice(decimal totalPrice) {
    return totalPrice.ToString("N0");
  }

  private static string? MapCustomerName(Customer? customer) {
    return customer?.Name;
  }

  private static string? MapPromoCode(Promotion? promotion) {
    return promotion?.PromoCode;
  }

  private static List<OrderItemDto> MapItems(List<OrderItem> items) {
    var itemMapper = new OrderItemMapper();
    return items.Select(item => itemMapper.ToDto(item)).ToList();
  }
}