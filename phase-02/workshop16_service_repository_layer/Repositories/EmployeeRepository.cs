using System;
using Microsoft.EntityFrameworkCore;
using workshop16_service_repository_layer.Data;
using workshop16_service_repository_layer.Models;

namespace workshop16_service_repository_layer.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _db.Employees
                        .OrderBy(e=> e.Id)
                        .ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        Employee? employee = await _db.Employees.FindAsync(id);

        return employee;
    }

    public async Task<bool> ExistsByEmployeeCodeAsync(string employeeCode)
    {
        bool exists = await _db.Employees.AnyAsync(e=>e.EmployeeCode == employeeCode);

        return exists;
    }

    public async Task AddAsync(Employee employee)
    {
       await _db.Employees.AddAsync(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
