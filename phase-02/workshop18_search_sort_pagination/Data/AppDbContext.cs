using System;
using Microsoft.EntityFrameworkCore;
using workshop18_search_sort_pagination.Models;

namespace workshop18_search_sort_pagination.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Employee> Employees => Set<Employee>();
}
