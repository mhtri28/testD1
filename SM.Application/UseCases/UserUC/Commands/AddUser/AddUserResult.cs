using SM.Application.DTOs;

namespace SM.Application.UseCases.UserUC.Commands.AddUser
{
    public record AddUserResult
    {
        public required UserDto User { get; init; }
    };
}
