using System;
using workshop09b_httpClient_external_api.Models;

namespace workshop09b_httpClient_external_api.Services;

public interface IEmployeeServices
{
    Task AddAsync(Employee employee);

    Task<Employee?> FindByCodeAsync(string employeeCode);

    Task<IReadOnlyList<Employee>> GetAllAsync();

    Task RemoveAsync(string employeeCode);

}
