using MediatR;
using SM.Application.Exceptions;
using SM.Application.Service;
using SM.Core.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.OrderUC.Commands.MarkOrderAsPaid;

public class MarkOrderAsPaidHandler(
  IOrderRepository orderRepository,
  IInventoryRepository inventoryRepository,
  IProductRepository productRepository,
  IPromotionRepository promotionRepository,
  ITransactionManager transactionManager
) : IRequestHandler<MarkOrderAsPaidCommand, MarkOrderAsPaidResult> {
  public async Task<MarkOrderAsPaidResult> Handle(MarkOrderAsPaidCommand cmd, CancellationToken ct) {
    // Execute all operations within a transaction
    return await transactionManager.ExecuteInTransactionAsync(async () => {
      // 1. Get order by ID with items
      var order = await orderRepository.GetByIdAsync(cmd.OrderId, ct);
      if (order == null) {
        throw new NotFoundException("Không tìm thấy đơn hàng");
      }

      // 2. Validate and decrease inventory for each item BEFORE marking as paid
      foreach (var item in order.Items) {
        // 2.1. Get product info for better error message
        var product = await productRepository.GetByIdAsync(item.ProductId, ct);
        var productName = product?.ProductName ?? item.ProductId.ToString();

        // 2.2. Get inventory
        var inventory = await inventoryRepository.GetByProductIdAsync(item.ProductId);
        if (inventory == null) {
          throw new NotFoundException($"Không tìm thấy tồn kho cho sản phẩm '{productName}'");
        }

        // 2.3. Check if inventory is sufficient
        if (inventory.Quantity < item.Quantity) {
          throw new OutOfStockException(
            $"Sản phẩm '{productName}' không đủ số lượng. " +
            $"Tồn kho hiện tại: {inventory.Quantity}, Yêu cầu: {item.Quantity}"
          );
        }

        // 2.4. Decrease inventory quantity
        try {
          inventory.DecreaseQuantity(item.Quantity);
          await inventoryRepository.UpdateAsync(inventory, ct);
        } catch (OutOfStockException ex) {
          throw new BadRequestException($"Lỗi cập nhật tồn kho cho sản phẩm '{productName}': {ex.Message}");
        }
      }

      if (order.Promotion != null) {
        var promotion = await promotionRepository.GetByIdAsync(order.Promotion.Id, ct);
        promotion!.IncrementUsedCount();
        await promotionRepository.UpdateAsync(promotion, ct);
      }

      // 3. Mark order as Paid (will throw InvalidStatusChangeException if not Pending)
      try {
        order.Paid();
      } catch (InvalidStatusChangeException ex) {
        throw new BadRequestException(ex.Message);
      }

      // 4. Update order in database
      await orderRepository.UpdateAsync(order, ct);

      // 5. Return result (transaction will be committed automatically)
      return new MarkOrderAsPaidResult {
        Message = "Đơn hàng đã được thanh toán thành công"
      };
    }, ct);
  }
}