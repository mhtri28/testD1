using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Application.Service.Storage;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Queries.GetProduct;

public class GetProductHandler(
  IProductRepository productRepository,
  IInventoryRepository inventoryRepository,
  IUrlResolver urlResolver
) : IRequestHandler<GetProductCommand, GetProductResult> {
  public async Task<GetProductResult> Handle(GetProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.GetByIdAsync(cmd.Id, ct);

    if (product == null) {
      throw new NotFoundException($"Không tìm thấy sản phẩm với Id: {cmd.Id}");
    }

    var mapper = new ProductMapper();
    var productDto = mapper.ToDto(product);
    productDto.Url = urlResolver.Resolve(productDto.Url);
    
    // Populate quantity from Inventory table
    var inventory = await inventoryRepository.GetByProductIdAsync(cmd.Id, ct);
    productDto.Quantity = inventory?.Quantity ?? 0; // Default to 0 if no inventory
    
    return new GetProductResult { Product = productDto };
  }
}