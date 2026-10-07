using System;
using workshop09_task_async_await.Exceptions;
using workshop09_task_async_await.Models;

namespace workshop09_task_async_await.Services;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new List<Employee>();

    public async Task AddAsync(Employee employee)
    {
        if(await FindByCodeAsync(employee.EmployeeCode) is not null)
        {
            throw new DuplicateEmployeeException(employee.EmployeeCode);
        }

        _employees.Add(employee);
    }

    public async Task<Employee?> FindByCodeAsync(string employeeCode)
    {   
        await Task.Delay(500);
        Employee? employee = _employees.FirstOrDefault(e => string.Equals(e.EmployeeCode, employeeCode, StringComparison.OrdinalIgnoreCase));
        return employee;
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync()
    {
        await   Task.Delay(500);
        return _employees;
    }

    public async Task RemoveAsync(string employeeCode)
    {
        var employee = await FindByCodeAsync(employeeCode);
        if(employee is null)
        {
            throw new EmployeeNotFoundException(employeeCode);
        }
        _employees.Remove(employee);
    }


}
