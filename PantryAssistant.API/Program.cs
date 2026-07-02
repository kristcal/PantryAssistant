using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PantryAssistant.API.Services;
using PantryAssistant.Domain.Interfaces;
using PantryAssistant.Infrastructure.Data;
using PantryAssistant.Infrastructure.Repositories;
using Scalar.AspNetCore;
using System.Text;
using FluentValidation;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// EF Core + SQL Server
builder.Services.AddDbContext<PantryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<PantryContext>()
    .AddDefaultTokenProviders();

// JWT autentifikacija
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Registracija Hangfire-a sa SQL Server storage
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));

// Pokretanje Hangfire servera
builder.Services.AddHangfireServer();

// Registracija servisa
builder.Services.AddScoped<ExpirationCheckService>();


builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

// Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");

// Hangfire Job — svake noci u ponoc
var lifetime = app.Services.GetRequiredService<IHostApplicationLifetime>();
lifetime.ApplicationStarted.Register(() =>
{
    RecurringJob.AddOrUpdate<ExpirationCheckService>(
        "check-expiring-ingredients",
        service => service.CheckExpiringIngredients(),
        Cron.Daily);
});

app.MapControllers();

app.Run();
