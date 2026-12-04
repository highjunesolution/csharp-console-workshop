using System;
using workshop18_search_sort_pagination.Common;
using workshop18_search_sort_pagination.Models;
using workshop18_search_sort_pagination.Models.Queries;

namespace workshop18_search_sort_pagination.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistsByEmployeeCodeAsync(string employeeCode, int? excludeId = null);

    void Add(Employee employee);

    Task SaveChangesAsync();

    void Remove(Employee employee);

    Task<PagedResult<Employee>> GetPagedAsync(EmployeeQueryOptions options);
}
