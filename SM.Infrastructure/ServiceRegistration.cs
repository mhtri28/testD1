using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SM.Application.Service;
using SM.Application.Service.Payment;
using SM.Application.Service.Security;
using SM.Application.Service.Storage;
using SM.Core.Repositories;
using SM.Infrastructure.Adapters;
using SM.Infrastructure.Adapters.Payment;
using SM.Infrastructure.Adapters.Security;
using SM.Infrastructure.Adapters.Storage;
using SM.Infrastructure.Database;
using SM.Infrastructure.Repositories;

namespace SM.Infrastructure;

public static class ServiceRegistration {
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config) {
    var connectionString = config.GetConnectionString("Default");
    services.AddDbContext<AppDbContext>(options =>
      options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
    );
    
    // Security 
    services
      .AddScoped<IJwt, Jwt>()
      .AddScoped<IPasswordHasher, PasswordHasher>();

    // Transaction Manager
    services.AddScoped<ITransactionManager, TransactionManager>();

    // Repositories
    services.AddRepositories();

    // ImageStorage
    services
      .AddScoped<IImageService, ImageService>()
      .AddScoped<IUrlResolver, UrlResolver>();

    // Payment
    services.AddScoped<IGatewayFactory, GatewayFactory>();

    return services;
  }

  private static void AddRepositories(this IServiceCollection services) {
    services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

    services
      .AddScoped<ICategoryRepository, CategoryRepository>()
      .AddScoped<ICustomerRepository, CustomerRepository>()
      .AddScoped<IInventoryRepository, InventoryRepository>()
      .AddScoped<IOrderRepository, OrderRepository>()
      .AddScoped<IPaymentRepository, PaymentRepository>()
      .AddScoped<IProductRepository, ProductRepository>()
      .AddScoped<IPromotionRepository, PromotionRepository>()
      .AddScoped<ISupplierRepository, SupplierRepository>()
      .AddScoped<IUserRepository, UserRepository>();
  }
}