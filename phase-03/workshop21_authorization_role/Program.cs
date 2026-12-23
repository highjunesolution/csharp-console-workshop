using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using workshop21_authorization_role.Data;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Repositories;
using workshop21_authorization_role.Repositories.Auth;
using workshop21_authorization_role.Services;
using workshop21_authorization_role.Services.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string defaultConnection =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("ConnectionString__DefaultConnection is required");



builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(defaultConnection);
});
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
