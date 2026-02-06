using System.Text.Json.Serialization;
using TextAdventure.Api.Middleware;
using TextAdventure.Application.Services;
using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Services;
using TextAdventure.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure JSON serialization
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Configure OpenAPI (built-in .NET 10 support)
builder.Services.AddOpenApi();

// Register domain services
builder.Services.AddSingleton<IRandomGenerator, CryptographicRandomGenerator>();
builder.Services.AddSingleton<IDiceExpressionParser, DiceExpressionParser>();
builder.Services.AddSingleton<IDiceRoller, DiceRoller>();
builder.Services.AddScoped<IDiceService, DiceService>();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }
