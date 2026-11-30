using System;
using workshop09b_httpClient_external_api.Exceptions;
using workshop09b_httpClient_external_api.Models;

namespace workshop09b_httpClient_external_api.Services;

public class EmployeeServices : IEmployeeServices
{
    private readonly List<Employee> _employees = new List<Employee>();

    public async Task AddAsync(Employee employee)
    {
        if(await FindByCodeAsync(employee.EmployeeCode) is not null) throw new DuplicateEmployeeException(employee.EmployeeCode);
        _employees.Add(employee);
    }

    public async Task<Employee?> FindByCodeAsync(string employeeCode)
    {
        await Task.Delay(500);
        return _employees.FirstOrDefault(e =>
            string.Equals(employeeCode, e.EmployeeCode, StringComparison.OrdinalIgnoreCase)
        );
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
    {
        await Task.Delay(500);
        return _employees;
    }

    public async Task RemoveAsync(string employeeCode)
    {
        Employee? employee = await FindByCodeAsync(employeeCode);
        if(employee is null) throw new EmployeeNotFoundException(employeeCode);

        _employees.Remove(employee);
    }
}
