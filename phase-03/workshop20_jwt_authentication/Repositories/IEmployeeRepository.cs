using System;
using workshop20_jwt_authentication.Common;
using workshop20_jwt_authentication.Models;
using workshop20_jwt_authentication.Models.Queries;

namespace workshop20_jwt_authentication.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistsByEmployeeCodeAsync(string employeeCode, int? excludeId = null);
    
    void Add(Employee employee);

    Task SaveChangesAsync();

    void Remove(Employee employee);

    Task<PageResult<Employee>> GetPageAsync(EmployeeQueryOptions options);
}
