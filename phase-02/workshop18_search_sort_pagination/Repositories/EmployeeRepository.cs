using Microsoft.EntityFrameworkCore;
using workshop18_search_sort_pagination.Common;
using workshop18_search_sort_pagination.Data;
using workshop18_search_sort_pagination.Models;
using workshop18_search_sort_pagination.Models.Queries;

namespace workshop18_search_sort_pagination.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _db;

    public EmployeeRepository(AppDbContext db)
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
            e.EmployeeCode == employeeCode && (!excludeId.HasValue || e.Id != excludeId.Value)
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
        Employee? employee = await _db.Employees.FindAsync(id);

        return employee;
    }


    public void Remove(Employee employee)
    {
        _db.Employees.Remove(employee);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResult<Employee>> GetPagedAsync(EmployeeQueryOptions options)
    {
        IQueryable<Employee> query = _db.Employees.AsNoTracking();

        // 1. Search / Filter
        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            string search = options.Search.Trim();
            query = query.Where(e =>
                e.EmployeeCode.Contains(search)
                || e.FullName.Contains(search)
                || (e.Department != null && e.Department.Contains(search))
            );
        }

        // 2. Count หลัง Filter
        int totalCount = await query.CountAsync();

        // 3. Sorting
        // switch options.SortBy
        bool descending = options.Descending;
        query = options.SortBy.ToLowerInvariant() switch
        {
            "employeecode" => descending
                ? query.OrderByDescending(e => e.EmployeeCode).ThenBy(e => e.Id)
                : query.OrderBy(e => e.EmployeeCode).ThenBy(e => e.Id),
            "fullname" => descending
                ? query.OrderByDescending(e => e.FullName).ThenBy(e => e.Id)
                : query.OrderBy(e => e.FullName).ThenBy(e => e.Id),
            _ => descending
                ? query.OrderByDescending(e => e.Id).ThenBy(e => e.Id)
                : query.OrderBy(e => e.Id).ThenBy(e => e.Id),
        };

        // 4. Pagination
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
}
