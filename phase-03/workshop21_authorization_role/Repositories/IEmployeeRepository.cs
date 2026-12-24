using System;
using workshop21_authorization_role.Common;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Models.Queries;

namespace workshop21_authorization_role.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistEmployeeCodeAsync(string employeeCode, int? excludeId = null);

    void Add(Employee employee);

    Task SaveChangesAsync();

    void Remove(Employee employee);

    Task<PagedResult<Employee>> PagedResultAsync(EmployeeQueryOptions options);
}
