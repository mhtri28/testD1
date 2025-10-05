using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;
using SM.Core.Enums;

namespace SM.Application.Mapper;

[Mapper]
public partial class PaymentMapper {
  public partial PaymentDto ToDto(Payment payment);

  private static string MapPaymentStatus(PaymentStatus status) {
    return status.ToString();
  }

  private static string MapPaymentMethod(PaymentMethod method) {
    return method.ToString();
  }
}