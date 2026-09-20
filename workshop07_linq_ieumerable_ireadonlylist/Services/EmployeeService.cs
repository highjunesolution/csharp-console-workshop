using System;
using workshop07_linq_ieumerable_ireadonlylist.Models;
using workshop07_linq_ieumerable_ireadonlylist.Services;

namespace workshop07_linq_ieumerable_ireadonlylist;

public class EmployeeService : IEmployeeService
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        bool isDuplicate = _employees.Any(e =>
            string.Equals(employee.EmployeeCode, e.EmployeeCode, StringComparison.OrdinalIgnoreCase)
        );
        if (isDuplicate)
        {
            throw new ArgumentException("Employee code already exists");
        }
        _employees.Add(employee);
    }

    public Employee? FindByCode(string employeeCode)
    {
        Employee? employee = _employees.FirstOrDefault(e =>
            string.Equals(e.EmployeeCode, employeeCode, StringComparison.OrdinalIgnoreCase)
        );
        return employee;
    }

    public IReadOnlyList<Employee> GetAll()
    {
        return _employees;
    }
}
