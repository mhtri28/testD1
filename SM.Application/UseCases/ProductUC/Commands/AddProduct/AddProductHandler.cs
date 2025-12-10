using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Commands.AddProduct;

public class AddProductHandler(
  IProductRepository productRepository,
  IInventoryRepository inventoryRepository
) : IRequestHandler<AddProductCommand, AddProductResult> {
  public async Task<AddProductResult> Handle(AddProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.AddAsync(
      new Product(
        cmd.CategoryId,
        cmd.SupplierId,
        cmd.Url ?? "https://www.shannonfj.com/wp-content/themes/divide-3.3/media/product-placeholder.jpg",
        cmd.ProductName,
        cmd.Price,
        cmd.Unit,
        cmd.Barcode
      ), ct);

    // Tạo inventory cho sản phẩm mới
    await inventoryRepository.AddAsync(
      new Inventory(product.Id, cmd.Quantity),
      ct
    );

    var mapper = new ProductMapper();
    var productDto = mapper.ToDto(product);
    productDto.Quantity = cmd.Quantity; // Set quantity from command
    return new AddProductResult { Product = productDto };
  }
}