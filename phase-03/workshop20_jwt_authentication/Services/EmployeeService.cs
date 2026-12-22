using System;
using workshop20_jwt_authentication.Common;
using workshop20_jwt_authentication.Dtos.Employee;
using workshop20_jwt_authentication.Models;
using workshop20_jwt_authentication.Models.Queries;
using workshop20_jwt_authentication.Repositories;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Services;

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
        var result = employees
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                Department = e.Department,
                IsActive = e.IsActive,
            })
            .ToList();

        return result;
    }

    public async Task<PageResult<EmployeeResponse>> GetPageAsync(EmployeeQueryRequest request)
    {
        EmployeeQueryOptions options = new()
        {
            Descending = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase),
            Page = request.Page,
            PageSize = request.PageSize,
            Search = request.Search,
            SortBy = request.SortBy,
        };
        var result = await _employeeRepository.GetPageAsync(options);

        var items = result
            .Items.Select(e =>
            {
                return new EmployeeResponse
                {
                    Id = e.Id,
                    Department = e.Department,
                    EmployeeCode = e.EmployeeCode,
                    FullName = e.FullName,
                    IsActive = e.IsActive,
                };
            })
            .ToList();

        return new PageResult<EmployeeResponse>
        {
            Items = items,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
        };
    }

    public async Task<EmployeeResponse?> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null)
        {
            return null;
        }

        return new EmployeeResponse
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            Department = employee.Department,
            FullName = employee.FullName,
            IsActive = employee.IsActive,
        };
    }

    public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
    {
        var result = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode);
        if(result)
        {
            return null;
        }

        var employee = new Employee
        {
            EmployeeCode = request.EmployeeCode,
            Department = request.Department,
            FullName = request.FullName,
        };
        _employeeRepository.Add(employee);
        await _employeeRepository.SaveChangesAsync();

        return new EmployeeResponse
        {
            Id = employee.Id,
            EmployeeCode = employee.EmployeeCode,
            Department = employee.Department,
            FullName = employee.FullName,
            IsActive = employee.IsActive
        };
        
    }

    public async Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if(employee is null)
        {
            return new UpdateEmployeeResult
            {
                Status = UpdateEmployeeStatus.NotFound
            };
        }

        var empCodeExists = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode, id);
        if(empCodeExists)
        {
            return new UpdateEmployeeResult
            {
                Status = UpdateEmployeeStatus.DuplicateEmployeeCode
            };
        }

        employee.Department = request.Department;
        employee.EmployeeCode = request.EmployeeCode;
        employee.FullName = request.FullName;
        employee.IsActive = request.IsActive;

        await _employeeRepository.SaveChangesAsync();

        return new UpdateEmployeeResult
        {
            Status = UpdateEmployeeStatus.Success,
            Employee = new EmployeeResponse
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Department = employee.Department,
                IsActive = employee.IsActive
            }
        };
    }

    public async Task<bool> DeleteByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if(employee is null)
        {
            return false;
        }

        _employeeRepository.Remove(employee);
        await _employeeRepository.SaveChangesAsync();

        return true;
    }
}
