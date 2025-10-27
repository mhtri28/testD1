using MediatR;
using SM.Application.DTOs;

namespace SM.Application.UseCases.SupplierUC.Commands.AddSupplier;

public record AddSupplierCommand(
    string Name,
    string? Phone,
    string? Email,
    string? Address
) : IRequest<AddSupplierResult>;