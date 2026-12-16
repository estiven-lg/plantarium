using Microsoft.EntityFrameworkCore;
using Plantarium.Api.Middleware;
using Plantarium.Modules.Auth.Extensions;
using Plantarium.Modules.Auth.Infrastructure.Persistence;
using Plantarium.Modules.Fruits.Extensions;
using Plantarium.Modules.Fruits.Infrastructure.Persistence;
using Plantarium.Modules.Plants.Extensions;
using Plantarium.Modules.Plants.Infrastructure.Persistence;
using Plantarium.Modules.Seeds.Extensions;
using Plantarium.Modules.Seeds.Infrastructure.Persistence;
using Plantarium.Modules.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("allowDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();
    });
});

// Services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
var connectionString = builder.Configuration.GetConnectionString("PlantariumDatabase");

builder.Services.AddDbContext<PlantDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddDbContext<FruitDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddDbContext<SeedDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddDbContext<AuthDbContext>(options => options.UseNpgsql(connectionString));

// middlewares
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Application Services
builder.Services.AddPlantsModule();
builder.Services.AddFruitsModule();
builder.Services.AddSeedsModule();
builder.Services.AddSharedModule();
builder.Services.AddAuthModule();

// healthcheck
builder
    .Services.AddHealthChecks()
    .AddNpgSql(
        sp =>
            sp.GetRequiredService<IConfiguration>().GetConnectionString("PlantariumDatabase")
            ?? throw new InvalidOperationException(
                "Connection string 'PlantariumDatabase' is not found."
            ),
        name: "postgres",
        tags: new[] { "db" }
    );

var app = builder.Build();

// HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("allowDev");
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

// health checks
app.MapHealthChecks("/health").AllowAnonymous();
app.MapHealthChecks("api/health").AllowAnonymous();

// authentication and autorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
