using Microsoft.EntityFrameworkCore;
using Finly.Data;
using Microsoft.AspNetCore.Identity;
using Finly.Models;
using Finly.Services;
using System.Diagnostics;
using Finly.Errors;
using Microsoft.AspNetCore.Mvc;
using Finly.Options;
using Microsoft.Extensions.Options;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;

Env.NoClobber().Load();

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddSingleton<DummyPasswordHash>();

var connectionString = builder.Configuration.GetConnectionString("DB");

builder.Services.AddDbContext<ContextDB>(options => options.UseNpgsql(connectionString));

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();

builder.Services.AddAuthorization();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var problem = context.ProblemDetails;
        var httpContext = context.HttpContext;

        problem.Extensions["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (problem is ValidationProblemDetails)
        {
            problem.Extensions["code"] = ErrorCodes.ValidationError;
            return;
        }

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            problem.Title = "An unexpected error occurred.";
            problem.Detail = null;
            problem.Extensions["code"] = ErrorCodes.InternalServerError;
            return;
        }

        var errorCode = problem.Status switch
        {
            StatusCodes.Status400BadRequest => ErrorCodes.BadRequest,

            StatusCodes.Status401Unauthorized => ErrorCodes.Unauthorized,

            StatusCodes.Status403Forbidden => ErrorCodes.Forbidden,

            StatusCodes.Status404NotFound => ErrorCodes.NotFound,

            StatusCodes.Status409Conflict => ErrorCodes.Conflict,

            _ => null
        };

        if (errorCode is not null)
        {
            problem.Extensions.TryAdd("code", errorCode);   
        }
    };
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Finly API V1"));
}

app.MapControllers();

app.Run();