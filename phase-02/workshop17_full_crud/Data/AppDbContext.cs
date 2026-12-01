using System;
using Microsoft.EntityFrameworkCore;
using workshop17_full_crud.Models;

namespace workshop17_full_crud.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
