using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Commands.UpdateProduct;

public class UpdateProductHandler(
  IProductRepository productRepository
) : IRequestHandler<UpdateProductCommand, Unit> {
  public async Task<Unit> Handle(UpdateProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.GetByIdAsync(cmd.Id, ct);
    if (product == null) {
      throw new NotFoundException("Không tìm thấy sản phẩm");
    }

    product.Update(cmd.ProductName, cmd.Url, cmd.Price, cmd.Unit, cmd.Barcode, cmd.Quantity);
    product.UpdateCategory(cmd.CategoryId);
    product.UpdateSupplier(cmd.SupplierId);

    await productRepository.UpdateAsync(product, ct);
    return Unit.Value;
  }
}