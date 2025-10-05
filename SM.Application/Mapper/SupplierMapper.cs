using Riok.Mapperly.Abstractions;
using SM.Application.DTOs;
using SM.Core.Entities;

namespace SM.Application.Mapper;

[Mapper]
public partial class SupplierMapper {
  public partial SupplierDto ToDto(Supplier supplier);
}