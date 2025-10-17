using Infrastructure;
using Application.Services;
using Application.Abstractions.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IUserManagementService, UserManagementService>();
builder.Services.AddInfrastructure();

var app = builder.Build();
app.MapControllers();
app.MapGet("/", () => "Hello World!");
app.Run();