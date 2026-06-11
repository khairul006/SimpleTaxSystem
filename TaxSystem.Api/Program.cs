// TaxSystem.Api/Program.cs
using TaxSystem.Core.Interfaces;
using TaxSystem.Infrastructure.Persistence;
using TaxSystem.Infrastructure.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the global DI Container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); // Modern .NET openAPI tool

// 2. Register our Custom Enterprise Services (Scoped matches HTTP Request lifetime)
builder.Services.AddScoped<ITaxLedger, FileTaxLedger>();
builder.Services.AddScoped<ITaxService, TaxService>();

var app = builder.Build();

// 3. Configure the HTTP request Pipeline (Middleware)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Map the Scalar UI route
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Tax System API")
               .WithTheme(ScalarTheme.DeepSpace) // Optional: Choose your favorite theme
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers(); // Maps our TaxController paths

app.Run();