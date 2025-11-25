using SM.Application.DTOs;

namespace SM.Application.UseCases.SupplierUC.Commands.AddSupplier;

public record AddSupplierResult {
  public required SupplierDto Supplier { get; init; }
}