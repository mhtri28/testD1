using MediatR;
using SM.Application.Mapper;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Commands.AddProduct;

public class AddProductHandler(
  IProductRepository productRepository
) : IRequestHandler<AddProductCommand, AddProductResult> {
  public async Task<AddProductResult> Handle(AddProductCommand cmd, CancellationToken ct) {
    var product = await productRepository.AddAsync(
      new Product(
        cmd.CategoryId,
        cmd.SupplierId,
        cmd.Url,
        cmd.ProductName,
        cmd.Price,
        cmd.Unit,
        cmd.Barcode,
        cmd.Quantity
      ), ct);
    var mapper = new ProductMapper();
    var productDto = mapper.ToDto(product);
    return new AddProductResult { Product = productDto };
  }
}