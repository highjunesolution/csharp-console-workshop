using System;
using Microsoft.EntityFrameworkCore;
using workshop12a_migrations_first.Models;

namespace workshop12a_migrations_first.Data;

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder
    )
    {
        optionsBuilder.UseSqlServer(
            @"Server=.\SQLEXPRESS;Database=CSharpWorkshopMigration;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}