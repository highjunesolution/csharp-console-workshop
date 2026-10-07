using System;
using workshop08_exception.Exceptions;
using workshop08_exception.Models;

namespace workshop08_exception.Services;

public class EmployeeService : IEmployeeService // EmployeeService เป็นคน implements IEmployeeService
{
    private readonly List<Employee> _employees = new List<Employee>();

    public void Add(Employee employee)
    {
        if(FindByCode(employee.EmployeeCode) is not null)
        {
            throw new DuplicateEmployeeException(employee.EmployeeCode);
        }
        _employees.Add(employee);
    }

    public Employee? FindByCode(string employeeCode)
    {
        var employee = _employees.FirstOrDefault(e=>string.Equals(e.EmployeeCode, employeeCode, StringComparison.OrdinalIgnoreCase));
        return employee;
    }

    public IReadOnlyList<Employee> GetAll()
    {
        return _employees;
    }

    public void Remove(string employeeCode)
    {
        var employee = FindByCode(employeeCode);
        if(employee is null)
        {
            throw new EmployeeNotFoundException(employeeCode);
        }

        _employees.Remove(employee);
    }
}
