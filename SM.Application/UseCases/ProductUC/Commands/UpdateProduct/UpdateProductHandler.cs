using MediatR;
using SM.Application.Exceptions;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Commands.UpdateProduct;

public class UpdateProductHandler(
  IProductRepository productRepository,
  IInventoryRepository inventoryRepository
) : IRequestHandler<UpdateProductCommand, Unit> {
  public async Task<Unit> Handle(UpdateProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.GetByIdAsync(cmd.Id, ct);
    if (product == null) {
      throw new NotFoundException("Không tìm thấy sản phẩm");
    }

    product.Update(cmd.ProductName, cmd.Url, cmd.Price, cmd.Unit, cmd.Barcode);
    product.UpdateCategory(cmd.CategoryId);
    product.UpdateSupplier(cmd.SupplierId);

    await productRepository.UpdateAsync(product, ct);
    
    // Cập nhật inventory nếu có
    if (cmd.Quantity.HasValue) {
      var inventory = await inventoryRepository.GetByProductIdAsync(cmd.Id, ct);
      if (inventory != null) {
        inventory.UpdateQuantity(cmd.Quantity.Value);
        await inventoryRepository.UpdateAsync(inventory, ct);
      } else {
        // Tạo mới nếu chưa có
        await inventoryRepository.AddAsync(new Inventory(cmd.Id, cmd.Quantity.Value), ct);
      }
    }
    
    return Unit.Value;
  }
}