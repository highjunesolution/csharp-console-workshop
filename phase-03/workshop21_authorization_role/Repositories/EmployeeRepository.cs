using System;
using Microsoft.EntityFrameworkCore;
using workshop21_authorization_role.Common;
using workshop21_authorization_role.Data;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Models.Queries;

namespace workshop21_authorization_role.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _db.Employees.OrderBy(e => e.Id).ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees.FindAsync(id);
    }

    public async Task<bool> ExistEmployeeCodeAsync(string employeeCode, int? excludeId = null)
    {
        var result = await _db.Employees.AnyAsync(e =>
            e.EmployeeCode == employeeCode && (!excludeId.HasValue || e.Id != excludeId.Value)
        );
        return result;
    }

    public void Add(Employee employee)
    {
        _db.Employees.Add(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public void Remove(Employee employee)
    {
        _db.Employees.Remove(employee);
    }

    public async Task<PagedResult<Employee>> PagedResultAsync(EmployeeQueryOptions options)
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
            "department" => descending
                ? query.OrderByDescending(e => e.Department).ThenBy(e => e.Id)
                : query.OrderBy(e => e.Department).ThenBy(e => e.Id),
            "fullname" => descending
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
            TotalCount = totalCount
        };
    }
}
