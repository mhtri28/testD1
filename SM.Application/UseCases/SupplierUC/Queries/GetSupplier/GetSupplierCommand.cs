using MediatR;
using SM.Application.DTOs;

namespace SM.Application.UseCases.SupplierUC.Queries.GetSupplier;

public record GetSupplierCommand : IRequest<GetSupplierResult>
{
    public Guid Id { get; init; }
}