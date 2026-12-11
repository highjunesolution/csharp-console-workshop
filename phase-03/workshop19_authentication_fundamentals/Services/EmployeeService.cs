using System;
using workshop19_authentication_fundamentals.Common;
using workshop19_authentication_fundamentals.Dtos;
using workshop19_authentication_fundamentals.Models;
using workshop19_authentication_fundamentals.Models.Queries;
using workshop19_authentication_fundamentals.Repositories;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
    {
        bool exists = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode);
        if (exists)
        {
            return null;
        }

        Employee employee = new Employee()
        {
            Department = request.Department,
            EmployeeCode = request.EmployeeCode,
            FullName = request.FullName,
        };

        _employeeRepository.Add(employee);

        await _employeeRepository.SaveChangesAsync();

        return new EmployeeResponse
        {
            Id = employee.Id,
            Department = employee.Department,
            EmployeeCode = employee.EmployeeCode,
            FullName = employee.FullName,
            IsActive = employee.IsActive,
        };
    }

    public async Task<bool> DeleteByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee is null)
        {
            return false;
        }

        _employeeRepository.Remove(employee);

        await _employeeRepository.SaveChangesAsync();

        return true;
    }

    public async Task<List<EmployeeResponse>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        List<EmployeeResponse> result = employees
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                Department = e.Department,
                FullName = e.FullName,
                IsActive = e.IsActive,
            })
            .ToList();

        return result;
    }

    public async Task<EmployeeResponse?> GetByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        return employee is null
            ? null
            : new EmployeeResponse
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                Department = employee.Department,
                FullName = employee.FullName,
                IsActive = employee.IsActive,
            };
    }

    public async Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeQueryRequest request)
    {
        EmployeeQueryOptions options = new()
        {
            Descending = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase),
            Page = request.Page,
            PageSize = request.PageSize,
            Search = request.Search,
            SortBy = request.SortBy
        };

        var result = await _employeeRepository.GetPagedAsync(options);

        var items = result.Items.Select(e =>
        {
            return new EmployeeResponse
            {
                Id = e.Id,
                Department = e.Department,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                IsActive = e.IsActive
            };
        }).ToList();

        return new PagedResult<EmployeeResponse>
        {
            Items = items,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }

    public async Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee is null)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.NotFound };
        }

        var exists = await _employeeRepository.ExistsByEmployeeCodeAsync(request.EmployeeCode, id);
        if (exists)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.DuplicateEmployeeCode };
        }

        employee.EmployeeCode = request.EmployeeCode;
        employee.FullName = request.FullName;
        employee.Department = request.Department;
        employee.IsActive = request.IsActive;

        await _employeeRepository.SaveChangesAsync();

        return new UpdateEmployeeResult
        {
            Status = UpdateEmployeeStatus.Success,
            Employee = new EmployeeResponse
            {
                Id = employee.Id,
                Department = employee.Department,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                IsActive = employee.IsActive,
            },
        };
    }
}
