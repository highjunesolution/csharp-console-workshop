using System;
using workshop08_exception.Exceptions;
using workshop08_exception.Models;

namespace workshop08_exception.Services;

public class EmployeeManager
{
    private readonly IEmployeeService _employeeService;

    // EmployeeManager ประกาศเพียงว่า “ฉันต้องการสิ่งที่ทำตามสัญญา IEmployeeService”
    // แต่ไม่ได้ตัดสินใจเองว่าจะใช้ implementation ตัวไหน ผู้สร้างจากภายนอกเป็นคนเลือกให้:
    // new EmployeeManager(new EmployeeService());

    // จึงสามารถเปลี่ยน implementation ได้ เช่น:
    // new EmployeeManager(new DatabaseEmployeeService());
    // new EmployeeManager(new ApiEmployeeService());
    // new EmployeeManager(new FakeEmployeeService());
    public EmployeeManager(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public void Register(Employee employee)
    {
        _employeeService.Add(employee);
    }

    public Employee? FindEmployee(string employeeCode)
    {
        return _employeeService.FindByCode(employeeCode);
    }

    public Employee GetEmployee(string employeeCode)
    {
        Employee? employee = _employeeService.FindByCode(employeeCode);
        if(employee is null)
        {
            throw new EmployeeNotFoundException(employeeCode);
        }

        return employee;
    }

    public void RemoveEmployee(string employeeCode)
    {
        _employeeService.Remove(employeeCode);
    }

    public IEnumerable<Employee> SearchByDepartment(string department)
    {
        return _employeeService
            .GetAll()
            .Where(e =>
                string.Equals(e.Department, department, StringComparison.OrdinalIgnoreCase)
            );
    }

    public IEnumerable<Employee> SearchByname(string search)
    {
        return _employeeService
            .GetAll()
            .Where(e => e.FullName.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    public IEnumerable<Employee> GetEmployeesByPay()
    {
        return _employeeService.GetAll().OrderByDescending(e => e.CalcualaptePay());
    }

    public decimal GetGrandTotalPay()
    {
        return _employeeService.GetAll().Sum(e => e.CalcualaptePay());
    }

    public IReadOnlyList<Employee> GetEmployees() => _employeeService.GetAll();
}
