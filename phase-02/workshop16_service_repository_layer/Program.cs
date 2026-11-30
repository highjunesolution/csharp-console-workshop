using Microsoft.EntityFrameworkCore;
using workshop16_service_repository_layer.Data;
using workshop16_service_repository_layer.Repositories;
using workshop16_service_repository_layer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
string connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new ArgumentNullException("ConnectionString__DefaultConnection is requried");

builder.Services.AddDbContext<AppDbContext>(
    (options) =>
    {
        options.UseSqlServer(connectionString);
    }
);


builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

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
