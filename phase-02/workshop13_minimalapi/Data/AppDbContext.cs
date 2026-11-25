using System;
using Microsoft.EntityFrameworkCore;
using workshop13_minimalapi.Models;

namespace workshop13_minimalapi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
