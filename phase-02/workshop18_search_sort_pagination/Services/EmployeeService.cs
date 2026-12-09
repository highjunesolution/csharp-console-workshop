using System;
using workshop18_search_sort_pagination.Common;
using workshop18_search_sort_pagination.Dtos.Employee;
using workshop18_search_sort_pagination.Models;
using workshop18_search_sort_pagination.Models.Queries;
using workshop18_search_sort_pagination.Repositories;
using workshop18_search_sort_pagination.Services.Results;

namespace workshop18_search_sort_pagination.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request)
    {
        bool employeeCodeExists = await _employeeRepository.ExistsByEmployeeCodeAsync(
            request.EmployeeCode
        );

        if (employeeCodeExists)
        {
            return null;
        }

        Employee employee = new()
        {
            EmployeeCode = request.EmployeeCode,
            FullName = request.FullName,
            Department = request.Department,
        };

        _employeeRepository.Add(employee);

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

    public async Task<EmployeeResponse?> GetEmployeeByIdAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        return employee is not null
            ? new EmployeeResponse
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Department = employee.Department,
                IsActive = employee.IsActive,
            }
            : null;
    }

    public async Task<List<EmployeeResponse>> GetEmployeesAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        List<EmployeeResponse> response = employees
            .Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                Department = e.Department,
                IsActive = e.IsActive,
            })
            .ToList();

        return response;
    }

    public async Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeQueryRequest request)
    {
        EmployeeQueryOptions options = new()
        {
            Search = request.Search,
            SortBy = request.SortBy,
            Descending = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase),
            Page = request.Page,
            PageSize = request.PageSize,
        };

        PagedResult<Employee> result = await _employeeRepository.GetPagedAsync(options);

        List<EmployeeResponse> items = result
            .Items.Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                Department = e.Department,
                IsActive = e.IsActive,
            })
            .ToList();

        return new PagedResult<EmployeeResponse>
        {
            Items = items,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
        };
    }

    public async Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee is null)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.NotFound };
        }

        bool employeeCodeExists = await _employeeRepository.ExistsByEmployeeCodeAsync(
            request.EmployeeCode,
            id
        );

        if (employeeCodeExists)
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
                EmployeeCode = employee.EmployeeCode,
                FullName = employee.FullName,
                Department = employee.Department,
                IsActive = employee.IsActive,
            },
        };
    }
}
