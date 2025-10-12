using MediatR;
using SM.Application.Exceptions;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Commands.RemoveProduct;

public class RemoveProductHandler(
  IProductRepository productRepository
) : IRequestHandler<RemoveProductCommand, Unit> {
  public async Task<Unit> Handle(RemoveProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.GetByIdAsync(cmd.Id, ct);
    if (product == null) {
      throw new NotFoundException("Không tìm thấy sản phẩm");
    }
    
    await productRepository.DeleteAsync(product, ct);
    return Unit.Value;
  }
}
