using System;
using Microsoft.EntityFrameworkCore;
using workshop14_controller_api.Models;

namespace workshop14_controller_api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
