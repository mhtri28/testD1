using MediatR;
using SM.Application.Exceptions;
using SM.Application.Mapper;
using SM.Application.Service.Storage;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Queries.GetProduct;

public class GetProductHandler(
  IProductRepository productRepository,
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
    return new GetProductResult { Product = productDto };
  }
}