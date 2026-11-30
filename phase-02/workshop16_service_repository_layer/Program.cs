using Microsoft.EntityFrameworkCore;
using workshop16_service_repository_layer.Data;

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
