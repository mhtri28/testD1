using MediatR;

namespace SM.Application.UseCases.AuthUC.Commands.UpdateProfile;

public record UpdateProfileCommand : IRequest<bool>
{
    public string Name { get; init; } = string.Empty;
    public string Phone { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
}