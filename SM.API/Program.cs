using SM.API.Extensions;
using SM.API.Middlewares;
using SM.Infrastructure;
using SM.Infrastructure.Adapters.Payment.Config;
using SM.Seeding;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

const string allowFrontendPolicy = "_AllowFrontendPolicy";

var allowedOrigins = builder.Configuration
  .GetSection("AllowedOrigins")
  .Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(allowFrontendPolicy, policy =>
    {
        policy.WithOrigins(allowedOrigins!)
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials();
    });
});

builder.Services.AddExtension(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// Config
builder.Services.Configure<VnPayProperties>(
  builder.Configuration.GetSection("VnPay")
);

builder.Services.AddScoped<MasterSeeder>();

var app = builder.Build();

if (Environment.GetCommandLineArgs().Contains("--seed"))
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<MasterSeeder>();

    await seeder.SeedAllAsync();

    Console.WriteLine("Database seeding completed successfully.");
    return;
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Endpoints API");
    c.DocExpansion(DocExpansion.None);
});
app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseHttpsRedirection();
app.UseCors(allowFrontendPolicy);
//app.UseAuthentication();
//app.UseAuthorization();
app.MapControllers();
app.UseStaticFiles();
app.Run();