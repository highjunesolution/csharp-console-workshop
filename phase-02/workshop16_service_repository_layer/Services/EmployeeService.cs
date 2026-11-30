using System;
using workshop16_service_repository_layer.Dtos.Employee;
using workshop16_service_repository_layer.Models;
using workshop16_service_repository_layer.Repositories;

namespace workshop16_service_repository_layer.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeResponse>> GetAllAsync()
    {
        List<Employee> employees = await _employeeRepository.GetAllAsync();

        return employees
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                Department = e.Department,
                FullName = e.FullName,
                IsActive = e.IsActive,
            })
            .ToList();
    }

    public async Task<EmployeeResponse?> GetByIdAsync(int id)
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id);

        if (employee is null)
        {
            return null;
        }

        return new EmployeeResponse
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            Department = employee.Department,
            IsActive = employee.IsActive,
        };
    }

    public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
    {
        if(await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode))
        {
            return null;
        }

        Employee employee = new()
        {
            EmployeeCode = request.EmployeeCode,
            FullName = request.FullName,
            Department = request.Department,
            IsActive = true
        };

        await _employeeRepository.AddAsync(employee);

        await _employeeRepository.SaveChangesAsync();
        return new EmployeeResponse
        {
          Id = employee.Id,
          EmployeeCode = employee.EmployeeCode,
          FullName = employee.FullName,
          Department = employee.Department,
          IsActive = employee.IsActive  
        };
    }
}
