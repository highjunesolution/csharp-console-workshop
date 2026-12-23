using System;
using Microsoft.EntityFrameworkCore;
using workshop21_authorization_role.Models;

namespace workshop21_authorization_role.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<AppUser> AppUsers => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>().HasIndex(e=>e.EmployeeCode).IsUnique();
    }
}
