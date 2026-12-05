using Microsoft.EntityFrameworkCore;
using Finly.Data;
using Microsoft.AspNetCore.Identity;
using Finly.Models;
using Finly.Services;
using Finly.Dtos;
var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var connectionString = builder.Configuration.GetConnectionString("DB");

builder.Services.AddDbContext<ContextDB>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Finly API V1"));
}

app.MapControllers();

app.Run();