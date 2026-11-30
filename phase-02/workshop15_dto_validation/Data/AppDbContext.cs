using System;
using Microsoft.EntityFrameworkCore;
using workshop15_dto_validation.Models;

namespace workshop15_dto_validation.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
