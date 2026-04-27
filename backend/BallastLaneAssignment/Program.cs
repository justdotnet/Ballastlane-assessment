using System.Text;
using BallastLaneAssignment.Application.Interfaces;
using BallastLaneAssignment.Application.Services;
using BallastLaneAssignment.Domain.Interfaces;
using BallastLaneAssignment.Infrastructure.Data;
using BallastLaneAssignment.Infrastructure.Repositories;
using BallastLaneAssignment.Infrastructure.Sql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Database — pick provider from config; default to PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

var dbProvider = builder.Configuration["DatabaseProvider"] ?? "PostgreSQL";

if (dbProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddSingleton<IDbConnectionFactory>(new SqlServerConnectionFactory(connectionString));
    builder.Services.AddScoped<IDatabaseInitializer, SqlServerDatabaseInitializer>();
    builder.Services.AddSingleton<ISqlDialect, SqlServerDialect>();
}
else
{
    builder.Services.AddSingleton<IDbConnectionFactory>(new PostgreSqlConnectionFactory(connectionString));
    builder.Services.AddScoped<IDatabaseInitializer, PostgreSqlDatabaseInitializer>();
    builder.Services.AddSingleton<ISqlDialect, PostgreSqlDialect>();
}

// Repositories
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IUserService, UserService>();

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT key is not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Initialize DB schema and seed data
using (var scope = app.Services.CreateScope())
{
    var dbInit = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
    await dbInit.InitializeAsync();
}

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors("ReactApp");
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
