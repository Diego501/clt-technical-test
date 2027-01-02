using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Api.Application.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

ConfigureDatabase(builder.Services, builder.Configuration);

var expectedKeyBytes = LoadApiKey(builder.Configuration);
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    if (!ValidateApiKey(context.Request, expectedKeyBytes))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return;
    }

    await next(context);
});

app.Run();

static void ConfigureDatabase(IServiceCollection services, IConfiguration configuration)
{
    var connectionString = configuration.GetConnectionString("DefaultConnection")
                           ?? throw new InvalidOperationException("Falta configurar DefaultConnection.");

    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(connectionString));
}

static bool ValidateApiKey(HttpRequest request, byte[] expectedKeyBytes)
{
    return request.Headers.TryGetValue("X-API-KEY", out var values)
        && values.Count == 1
        && CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(values.ToString()), expectedKeyBytes);
}

static byte[] LoadApiKey(IConfiguration configuration)
{
    var apiKey = configuration["ApiKey"];

    if (string.IsNullOrWhiteSpace(apiKey))
    {
        throw new InvalidOperationException("Falta configurar ApiKey.");
    }

    return Encoding.UTF8.GetBytes(apiKey);
}
