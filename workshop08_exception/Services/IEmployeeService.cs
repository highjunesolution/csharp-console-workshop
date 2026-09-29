using System;
using workshop08_exception.Models;

namespace workshop08_exception.Services;

public interface IEmployeeService
{
    void Add(Employee employee);
    Employee? FindByCode(string employeeCode);
    IReadOnlyList<Employee> GetAll();
    void Remove(string employeeCode);
}
