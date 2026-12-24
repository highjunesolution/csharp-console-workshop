using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using workshop21_authorization_role.Authorization;
using workshop21_authorization_role.Authorization.Handlers;
using workshop21_authorization_role.Authorization.Requirements;
using workshop21_authorization_role.Data;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Options;
using workshop21_authorization_role.Repositories;
using workshop21_authorization_role.Repositories.Auth;
using workshop21_authorization_role.Services;
using workshop21_authorization_role.Services.Auth;
using workshop21_authorization_role.Services.Jwt;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string defaultConnection =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("ConnectionString__DefaultConnection is required");

JwtSettings jwtSettings =
    builder.Configuration.GetRequiredSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT Configuration is missing");

var keyBytes = Convert.FromBase64String(jwtSettings.Key);

if (
    keyBytes.Length < 32
    || string.IsNullOrWhiteSpace(jwtSettings.Issuer)
    || string.IsNullOrWhiteSpace(jwtSettings.Audience)
    || jwtSettings.ExpirationMinutes <= 0
)
{
    throw new InvalidOperationException("Invalid JWT Configuration");
}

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

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddScoped<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthorizationHandler, ActiveAccountHandler>();

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            NameClaimType = "name",
            RoleClaimType = "role",

            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        AppPermission.EmployeesRead,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim("permission", AppPermission.EmployeesRead);
        }
    );

    options.AddPolicy(
        AppPermission.EmployeeCreate,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim("permission", AppPermission.EmployeeCreate);
        }
    );

    options.AddPolicy(
        AppPermission.EmployeesUpdate,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim("permission", AppPermission.EmployeesUpdate);
        }
    );

    options.AddPolicy(
        AppPermission.EmployeesDelete,
        policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireClaim("permission", AppPermission.EmployeesDelete);

            policy.AddRequirements(new ActiveAccountRequirement());
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
