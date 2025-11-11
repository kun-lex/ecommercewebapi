using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using EcommerceWebApi.Data;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// ✅ Load environment variables
Env.Load();

// ✅ Configure PostgreSQL
var postgresConnection = Environment.GetEnvironmentVariable("POSTGRES_CONNECTION");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(postgresConnection));

// ✅ Configure Redis
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION")
    ?? throw new InvalidOperationException("REDIS_CONNECTION not found in .env");

builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    ConnectionMultiplexer.Connect(redisConnection));

// ✅ Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ✅ Enable Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ✅ Middleware
app.UseHttpsRedirection();

app.MapGet("/", () => "Hello from .NET 9 backend 🚀");

// ✅ Example DB test endpoint
app.MapGet("/db-check", (AppDbContext db) =>
{
    var users = db.Users.Count();
    return Results.Ok(new { message = "DB Connected ✅", users });
});

// ✅ Example Redis test endpoint
app.MapGet("/redis-check", (IConnectionMultiplexer redis) =>
{
    var db = redis.GetDatabase();
    db.StringSet("ping", "pong");
    var value = db.StringGet("ping");
    return Results.Ok(new { message = "Redis Connected ✅", value });
});

app.Run();
