using System;
using Microsoft.EntityFrameworkCore;
using workshop19_authentication_fundamentals.Common;
using workshop19_authentication_fundamentals.Data;
using workshop19_authentication_fundamentals.Models;
using workshop19_authentication_fundamentals.Models.Queries;

namespace workshop19_authentication_fundamentals.Repositories;

public class EmployeeRespository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRespository(AppDbContext db)
    {
        _db = db;
    }

    public void Add(Employee employee)
    {
        _db.Employees.Add(employee);
    }

    public async Task<bool> ExistsByEmployeeCodeAsync(string employeeCode, int? excludeId = null)
    {
        bool exists = await _db.Employees.AnyAsync(e =>
            e.EmployeeCode == employeeCode && (!excludeId.HasValue || excludeId.Value != e.Id)
        );

        return exists;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        List<Employee> employees = await _db.Employees.OrderBy(e => e.Id).ToListAsync();

        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees.FindAsync(id);
    }

    public async Task<PagedResult<Employee>> GetPagedAsync(EmployeeQueryOptions options)
    {
        IQueryable<Employee> query = _db.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            string search = options.Search.Trim();
            query = query.Where(e =>
                e.EmployeeCode.Contains(search)
                || e.FullName.Contains(search)
                || (e.Department != null && e.Department.Contains(search))
            );
        }

        int totalCount = await query.CountAsync();

        bool descending = options.Descending;
        query = options.SortBy.ToLowerInvariant() switch
        {
            "employeecode" => descending
                ? query.OrderByDescending(e => e.EmployeeCode).ThenBy(e => e.Id)
                : query.OrderBy(e => e.EmployeeCode).ThenBy(e => e.Id),
            nameof(Employee.FullName.ToLower) => descending
                ? query.OrderByDescending(e => e.FullName).ThenBy(e => e.Id)
                : query.OrderBy(e => e.FullName).ThenBy(e => e.Id),
            _ => descending ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id),
        };

        int skip = (options.Page - 1) * options.PageSize;
        List<Employee> employees = await query.Skip(skip).Take(options.PageSize).ToListAsync();

        return new PagedResult<Employee>
        {
            Items = employees,
            Page = options.Page,
            PageSize = options.PageSize,
            TotalCount = totalCount,
        };
    }

    public void Remove(Employee employee)
    {
        _db.Employees.Remove(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
