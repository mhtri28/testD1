using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SM.Application.UseCases.ProductUC.Commands.AddProduct;

public record AddProductCommand : IRequest<AddProductResult> {
  [Required(ErrorMessage = "CategoryId là bắt buộc")]
  public Guid CategoryId { get; init; }
  
  [Required(ErrorMessage = "SupplierId là bắt buộc")]
  public Guid SupplierId { get; init; }
  
  [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
  [StringLength(200, ErrorMessage = "Tên sản phẩm không được vượt quá 200 ký tự")]
  public string ProductName { get; init; } = string.Empty;
  
  [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0")]
  public decimal Price { get; init; }
  
  [Required(ErrorMessage = "Đơn vị là bắt buộc")]
  [StringLength(50, ErrorMessage = "Đơn vị không được vượt quá 50 ký tự")]
  public string Unit { get; init; } = "pcs";
  
  [StringLength(100, ErrorMessage = "Barcode không được vượt quá 100 ký tự")]
  public string? Barcode { get; init; }
}
