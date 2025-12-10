using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Application.Service.Security;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.CreateOrder;

public class CreateOrderHandler(
  IOrderRepository orderRepository,
  IProductRepository productRepository,
  ICustomerRepository customerRepository,
  IInventoryRepository inventoryRepository,
  IPromotionRepository promotionRepository,
  ICurrentUser currentUser
) : IRequestHandler<CreateOrderCommand, CreateOrderResult> {
  public async Task<CreateOrderResult> Handle(CreateOrderCommand cmd, CancellationToken ct) {
    // 1. Validate customer exists
    var customer = await customerRepository.GetByIdAsync(cmd.CustomerId, ct);
    if (customer == null) {
      throw new NotFoundException("Không tìm thấy khách hàng");
    }

    // 2. Validate items not empty (already checked by [MinLength] but double check)
    if (cmd.Items.Count == 0) {
      throw new BadRequestException("Đơn hàng phải có ít nhất 1 sản phẩm");
    }

    // 3. Get current user ID (staff/admin creating order)
    var userId = currentUser.Id;

    // 4. Create order entity (without promotion for now)
    var order = new Order(cmd.CustomerId, userId);

    // 5. Process each order item
    var orderItems = new List<OrderItem>();

    foreach (var item in cmd.Items) {
      // 5.1. Validate product exists
      var product = await productRepository.GetByIdAsync(item.ProductId, ct);
      if (product == null) {
        throw new NotFoundException($"Không tìm thấy sản phẩm với Id: {item.ProductId}");
      }

      // 5.2. Validate quantity > 0 (already checked by [Range] but double check)
      if (item.Quantity <= 0) {
        throw new BadRequestException($"Số lượng sản phẩm '{product.ProductName}' phải lớn hơn 0");
      }

      // 5.3. Check inventory availability (but don't decrease yet - only check when Pending -> Paid)
      var inventory = await inventoryRepository.GetByProductIdAsync(item.ProductId, ct);
      if (inventory == null) {
        throw new NotFoundException($"Không tìm thấy tồn kho cho sản phẩm '{product.ProductName}'");
      }

      if (inventory.Quantity < item.Quantity) {
        throw new OutOfStockException(
          $"Sản phẩm '{product.ProductName}' không đủ số lượng. " +
          $"Tồn kho: {inventory.Quantity}, Yêu cầu: {item.Quantity}"
        );
      }

      // 5.4. Create order item
      var orderItem = new OrderItem(order.Id, product.Id, item.Quantity, product.Price);
      orderItems.Add(orderItem);
    }

    // 6. Set items to order
    order.SetItems(orderItems);
    if (cmd.PromoCode is not null) {
      var promotion = await promotionRepository.GetActiveByPromoCodeAsync(cmd.PromoCode, ct);
      if (promotion != null) {
        if (order.TotalPrice < promotion.MinOrderAmount) {
          throw new BadRequestException(
            $"Đơn hàng chưa đủ điều kiện áp dụng mã giảm giá. " +
            $"Giá trị đơn hàng tối thiểu: {promotion.MinOrderAmount:N0} VNĐ. " +
            $"Giá trị đơn hàng hiện tại: {order.TotalPrice:N0} VNĐ"
          );
        }

        var discountAmount = promotion.DiscountType == DiscountType.Fixed
          ? promotion.DiscountValue
          : order.TotalPrice * (promotion.DiscountValue / 100);
        order.ApplyPromotion(promotion.Id, discountAmount);
      } else {
        throw new NotFoundException("Không tìm thấy mã giảm giá: " + cmd.PromoCode);
      }
    }

    // 7. Save order to database
    await orderRepository.AddAsync(order, ct);

    // 8. Map to DTO and return
    var mapper = new OrderMapper();
    var orderDto = mapper.ToDto(order);

    return new CreateOrderResult { Order = orderDto };
  }
}