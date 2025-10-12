using MediatR;

namespace SM.Application.UseCases.UserUC.Commands.UpdateUser
{
    public record UpdateUserCommand
    (Guid Id, string? Password, string? FullName, string? Role) : IRequest<UpdateUserResult>;
}
