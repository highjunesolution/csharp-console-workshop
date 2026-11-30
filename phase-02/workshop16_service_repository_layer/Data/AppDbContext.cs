using System;
using Microsoft.EntityFrameworkCore;
using workshop16_service_repository_layer.Models;

namespace workshop16_service_repository_layer.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
