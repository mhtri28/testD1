using System.Linq.Expressions;
using MediatR;
using SM.Application.Mapper;
using SM.Application.Service.Storage;
using SM.Core.Entities;
using SM.Core.Repositories;

namespace SM.Application.UseCases.ProductUC.Queries.GetProducts;

public class GetProductsHandler(
  IProductRepository productRepository,
  IInventoryRepository inventoryRepository,
  IUrlResolver urlResolver
) : IRequestHandler<GetProductsCommand, GetProductsResult> {
  public async Task<GetProductsResult> Handle(GetProductsCommand cmd, CancellationToken ct) {
    Expression<Func<Product, bool>> criteria = x =>
      (string.IsNullOrEmpty(cmd.SearchTerm) || x.ProductName.Contains(cmd.SearchTerm) || x.Barcode.Contains(cmd.SearchTerm)) &&
      (!cmd.CategoryId.HasValue || x.CategoryId == cmd.CategoryId.Value) &&
      (!cmd.SupplierId.HasValue || x.SupplierId == cmd.SupplierId.Value) &&
      (!cmd.MinPrice.HasValue || x.Price >= cmd.MinPrice.Value) &&
      (!cmd.MaxPrice.HasValue || x.Price <= cmd.MaxPrice.Value) &&
      (string.IsNullOrEmpty(cmd.Unit) || x.Unit == cmd.Unit);

    var products = await productRepository.GetByCriteriaAsync(criteria, cmd.Page, cmd.PageSize, ct);
    var mapper = new ProductMapper();
    var productDtos = products
      .Select(product => mapper.ToDto(product))
      .ToList();

   
    foreach (var productDto in productDtos) {
      productDto.Url = urlResolver.Resolve(productDto.Url);
      var inventory = await inventoryRepository.GetByProductIdAsync(productDto.Id, ct);
      productDto.Quantity = inventory?.Quantity ?? 0; 
    }

    var total = await productRepository.CountAsync(criteria, ct);

    return new GetProductsResult {
      Products = productDtos,
      Total = total
    };
  }
}