using System.ComponentModel.DataAnnotations;
using MediatR;

namespace SM.Application.UseCases.OrderUC.Commands.CreateOrder;

public record CreateOrderCommand : IRequest<CreateOrderResult> {
  [Required(ErrorMessage = "CustomerId là bắt buộc")]
  public Guid CustomerId { get; init; }

  [Required(ErrorMessage = "Items là bắt buộc")]
  [MinLength(1, ErrorMessage = "Đơn hàng phải có ít nhất 1 sản phẩm")]
  public List<OrderItemRequest> Items { get; init; } = [];

  public string? PromoCode { get; init; }
}

public record OrderItemRequest {
  [Required(ErrorMessage = "ProductId là bắt buộc")]
  public Guid ProductId { get; init; }

  [Required(ErrorMessage = "Quantity là bắt buộc")]
  [Range(1, int.MaxValue, ErrorMessage = "Quantity phải lớn hơn 0")]
  public int Quantity { get; init; }
}