using System;
using workshop09b_httpClient_external_api.Exceptions;
using workshop09b_httpClient_external_api.Models;

namespace workshop09b_httpClient_external_api.Services;

public class EmployeeManager
{
    private readonly IEmployeeServices _employeeServices;

    public EmployeeManager(IEmployeeServices employeeServices)
    {
        _employeeServices = employeeServices;
    }

    public async Task RegisterAsync(Employee employee)
    {
        await _employeeServices.AddAsync(employee);
    }

    public async Task<Employee> FindEmployeeAsync(string employeeCode)
    {
        Employee? employee = await _employeeServices.FindByCodeAsync(employeeCode);
        if(employee is null ) throw new EmployeeNotFoundException(employeeCode);
        return employee;
    }

    public async Task RemoveEmployeeAsync(string employeeCode)
    {
        await _employeeServices.RemoveAsync(employeeCode);
    }

    public async Task<IEnumerable<Employee>> SearchByDepartmentAsync(string department)
    {
        var employees = await _employeeServices.GetAllAsync();
        return employees.Where(e=> string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase));
        
    }


    public async Task<IEnumerable<Employee>> SearchByNameAsync(string search)
    {
        return (await _employeeServices.GetAllAsync()).Where(e=> e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

}
