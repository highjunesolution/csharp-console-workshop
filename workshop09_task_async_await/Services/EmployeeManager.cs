using System;
using workshop09_task_async_await.Exceptions;
using workshop09_task_async_await.Models;

namespace workshop09_task_async_await.Services;

public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    public EmployeeManager(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task RegisterAsync(Employee employee)
    {
        await _employeeService.AddAsync(employee);
    }

    public async Task<Employee?> FindEmployeeAsync(string employeeCode)
    {
        return await _employeeService.FindByCodeAsync(employeeCode);
    }

    public async Task<Employee> GetEmployeeAsync(string employeeCode)
    {
        Employee? employee = await _employeeService.FindByCodeAsync(employeeCode);

        if (employee is null)
        {
            throw new EmployeeNotFoundException(employeeCode);
        }

        return employee;
    }

    public async Task RemoveEmployeeAsync(string employeeCode)
    {
        await _employeeService.RemoveAsync(employeeCode);
    }

    public async Task<IEnumerable<Employee>> SearchByDepartmentAsync(string department)
    {
        var employess = await _employeeService.GetAllAsync();

        return employess.Where(e =>
            string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase)
        );
    }

    public async Task<IEnumerable<Employee>> SearchByNameAsync(string search)
    {
        return (await _employeeService.GetAllAsync()).Where(e =>
            e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
        );
    }
}
