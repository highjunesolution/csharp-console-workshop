using System;
using workshop19_authentication_fundamentals.Common;
using workshop19_authentication_fundamentals.Models;
using workshop19_authentication_fundamentals.Models.Queries;

namespace workshop19_authentication_fundamentals.Repositories;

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
