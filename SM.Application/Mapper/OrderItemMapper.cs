using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;

namespace SM.Application.Mapper;

[Mapper]
public partial class OrderItemMapper {
  [MapProperty(nameof(OrderItem.Product), nameof(OrderItemDto.ProductName), Use = nameof(MapProductName))]
  [MapperIgnoreSource(nameof(OrderItem.OrderId))]
  public partial OrderItemDto ToDto(OrderItem item);

  private static string? MapProductName(Product? product) {
    return product?.ProductName;
  }
}