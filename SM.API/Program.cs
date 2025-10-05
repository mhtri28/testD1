using SM.API.Extensions;
using SM.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

const string allowFrontendPolicy = "_AllowFrontendPolicy";

var allowedOrigins = builder.Configuration
  .GetSection("AllowedOrigins")
  .Get<string[]>();

builder.Services.AddCors(options => {
  options.AddPolicy(allowFrontendPolicy, policy => {
    policy.WithOrigins(allowedOrigins!)
      .AllowAnyHeader()
      .AllowAnyMethod()
      .AllowCredentials();
  });
});

builder.Services.AddExtension(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "Endpoints API"); });
app.UseHttpsRedirection();
app.UseCors(allowFrontendPolicy);
app.UseAuthentication();

app.MapControllers();
app.Run();