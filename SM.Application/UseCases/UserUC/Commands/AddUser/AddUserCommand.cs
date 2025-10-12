using MediatR;

namespace SM.Application.UseCases.UserUC.Commands.AddUser
{
    public record AddUserCommand
    (string UserName, string Password, string FullName, string Role) : IRequest<AddUserResult>;
}
