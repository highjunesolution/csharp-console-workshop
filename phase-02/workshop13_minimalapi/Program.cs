using Microsoft.EntityFrameworkCore;
using workshop13_minimalapi.Data;
using workshop13_minimalapi.Models;

//    builder
//    │
//    ├── Configuration
//    ├── Services / DI
//    ├── Logging
//    ├── Environment
//    └── Web Server configuration
var builder = WebApplication.CreateBuilder(args);
string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


// =================
// REGISTER SERVICES
// =================
// ConnectionString
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));


var app = builder.Build(); // WebApplication หลัง build

// =================
// HTTP PIPELINE / ENDPOINTS
// =================


app.MapGet("/", () => "Workshop 13 Minimal API"); // กำหนด GET Endpoint
app.MapGet("/api/employees", async (AppDbContext db) => 
{
    return await db.Employees
                    .OrderBy(e=>e.Id)
                    .ToListAsync();
});

app.MapGet("/api/employees/{id}", async (int id, AppDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if(employee is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(employee);
});

app.Run();
