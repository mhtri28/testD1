using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class PromotionMapper {
  public partial PromotionDto ToDto(Promotion promotion);

  private static string MapDiscountType(DiscountType type) {
    return type.ToString();
  }

  private static string MapPromotionStatus(PromotionStatus status) {
    return status.ToString();
  }
}