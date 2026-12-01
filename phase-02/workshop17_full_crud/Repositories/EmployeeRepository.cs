using System;
using Microsoft.EntityFrameworkCore;
using workshop17_full_crud.Data;
using workshop17_full_crud.Models;

namespace workshop17_full_crud.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        var employees = await _db.Employees.OrderBy(e => e.Id).ToListAsync();
        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        Employee? employee = await _db.Employees.FindAsync(id);

        return employee;
    }

    public async Task<bool> ExistsByEmployeeCodeAsync(string employeeCode, int? excludeId = null)
    {
        bool exists = await _db.Employees.AnyAsync(e =>
            e.EmployeeCode == employeeCode && (!excludeId.HasValue || e.Id != excludeId.Value)
        );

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

    public void Remove(Employee employee)
    {
        _db.Employees.Remove(employee);
    }
}
