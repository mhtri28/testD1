using MediatR;
using SM.Application.Service;
using SM.Application.Service.Security;
using SM.Core.Entities;
using SM.Core.Enums;
using SM.Core.Repositories;

namespace SM.Application.UseCases.AuthUC.Commands.RegisterCustomer;

public class RegisterCustomerHandler(
  IUserRepository userRepository,
  ICustomerRepository customerRepository,
  IPasswordHasher passwordHasher,
  ITransactionManager transactionManager
) : IRequestHandler<RegisterCustomerCommand, RegisterCustomerResult>
{
    public async Task<RegisterCustomerResult> Handle(RegisterCustomerCommand cmd, CancellationToken ct)
    {
        // check existing username
        var existed = await userRepository.GetByUsernameAsync(cmd.Username);
        if (existed != null) throw new ArgumentException("Username đã tồn tại");

        var hashed = passwordHasher.HashPassword(cmd.Password);
        var user = new User(cmd.Username, hashed, cmd.FullName, Role.Customer);

        await transactionManager.ExecuteInTransactionAsync(async () =>
        {
            await userRepository.AddAsync(user, ct);

            var customer = new Customer(cmd.Name, string.IsNullOrWhiteSpace(cmd.Phone) ? null : cmd.Phone, string.IsNullOrWhiteSpace(cmd.Email) ? null : cmd.Email, string.IsNullOrWhiteSpace(cmd.Address) ? null : cmd.Address);
            customer.SetId(user.Id);
            await customerRepository.AddAsync(customer, ct);
        }, ct);

        return new RegisterCustomerResult("Đăng ký tài khoản customer thành công");
    }
}
