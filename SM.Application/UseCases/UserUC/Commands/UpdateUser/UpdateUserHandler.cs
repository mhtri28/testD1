using MediatR;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.UserUC.Commands.UpdateUser
{
    public class UpdateUserHandler(IUserRepository userRepository) : IRequestHandler<UpdateUserCommand, UpdateUserResult>
    {
        public async Task<UpdateUserResult> Handle(UpdateUserCommand command, CancellationToken ct)
        {

            var user = await userRepository.GetByIdAsync(command.Id);

            if (command.FullName is not null)
            {
                user.UpdateFullName(command.FullName);
            }
            if (command.Role != null)
                user.UpdateRole((Role)Enum.Parse(typeof(Role), command.Role));

            await userRepository.UpdateAsync(user);

            return new UpdateUserResult("Cập nhật thông tin người dùng thành công");
        }
    }
}
