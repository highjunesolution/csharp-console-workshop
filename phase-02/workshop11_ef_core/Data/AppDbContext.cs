using System;
using Microsoft.EntityFrameworkCore;
using workshop11_ef_core.Models;

namespace workshop11_ef_core.Data;

// DbContext คือ object ที่ EF Core ใช้เป็น ตัวกลางระหว่าง C# กับ Database
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    // DbSet<Employee>
    // → จุดเริ่มต้นสำหรับ Query Employee จาก Database
    public DbSet<Employee> Employees => Set<Employee>();
}
