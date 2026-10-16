using System;
using workshop08b_nullable_file_json.Exceptions;
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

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

    public async Task<Employee> FindEmployeeAsync(string employeeCode)
    {
        Employee? employee = await _employeeService.FindByCodeAsync(employeeCode);
        if(employee is null) throw new EmployeeNotFoundException(employeeCode);

        return employee;
    }

    public async Task RemoveEmployeeAsync(string employeeCode)
    {
        await _employeeService.RemoveAsync(employeeCode);
    }

    public async Task<IEnumerable<Employee>> SearchByDepartmentAsync(string department)
    {
        var employee = await _employeeService.GetAllAsync();
        return employee.Where(e=>string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Employee>> SearchByNameAsync(string search)
    {
        var employee = await _employeeService.GetAllAsync();
        return employee.Where(e=>e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
    }
}
