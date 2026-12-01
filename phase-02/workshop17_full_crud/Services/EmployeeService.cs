using System;
using workshop17_full_crud.Dtos.Employee;
using workshop17_full_crud.Models;
using workshop17_full_crud.Repositories;
using workshop17_full_crud.Services.Results;

namespace workshop17_full_crud.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<EmployeeResponse>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();

        List<EmployeeResponse> employeeResponses = employees
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                Department = e.Department,
                IsActive = e.IsActive,
            })
            .ToList();

        return employeeResponses;
    }

    public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
    {
        bool exists = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode);
        if (exists)
        {
            return null;
        }

        Employee employee = new()
        {
            EmployeeCode = request.EmployeeCode,
            FullName = request.FullName,
            Department = request.Department,
        };

        await _employeeRepository.AddAsync(employee);
        await _employeeRepository.SaveChangesAsync();

        return new EmployeeResponse
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            Department = employee.Department,
            IsActive = employee.IsActive,
        };
    }

    public async Task<EmployeeResponse?> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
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

    public async Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id);
        if (employee is null)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.NotFound };
        }

        bool exists = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode, id);
        if (exists)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.DuplicateEmployeeCode };
        }

        employee.EmployeeCode = request.EmployeeCode;
        employee.FullName = request.FullName;
        employee.Department = request.Department;
        employee.IsActive = request.IsActive;

        await _employeeRepository.SaveChangesAsync();

        EmployeeResponse updatedEmployee = new()
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            Department = employee.Department,
            IsActive = employee.IsActive,
        };

        return new UpdateEmployeeResult
        {
            Status = UpdateEmployeeStatus.Success,
            Employee = updatedEmployee
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id);
        if(employee is null)
        {
            return false;
        }

        _employeeRepository.Remove(employee);

        await _employeeRepository.SaveChangesAsync();

        return true;
    }
}
