using MediatR;

namespace SM.Application.UseCases.SupplierUC.Commands.RemoveSupplier;

public record RemoveSupplierCommand : IRequest<Unit>
{
    public Guid Id { get; init; }
}
