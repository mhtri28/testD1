using MediatR;
using SM.Application.Mapper;
using SM.Application.Service.Security;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.UserUC.Commands.AddUser
{
    public class AddUserHandler(IUserRepository userRepository, IPasswordHasher passwordHasher) : IRequestHandler<AddUserCommand, AddUserResult>
    {


        public async Task<AddUserResult> Handle(AddUserCommand command, CancellationToken ct)
        {
            var password = "12345678";
            var user = new User(command.UserName, passwordHasher.HashPassword(password), command.FullName, (Role)Enum.Parse(typeof(Role), command.Role));
            await userRepository.AddAsync(user);
            var mapper = new UserMapper();
            var userdto = mapper.ToDto(user);

            return new AddUserResult { User = userdto };
        }
    }
}
