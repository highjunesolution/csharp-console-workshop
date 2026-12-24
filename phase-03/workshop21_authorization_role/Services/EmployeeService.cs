using System;
using workshop21_authorization_role.Common;
using workshop21_authorization_role.Dtos.Employee;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Models.Queries;
using workshop21_authorization_role.Repositories;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Services;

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
        if (employee == null)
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

    public async Task<EmployeeResponse?> CreateEmployeeAsync(CreateEmployeeRequest request)
    {
        bool employeeCodeExists = await _employeeRepository.ExistEmployeeCodeAsync(
            request.EmployeeCode
        );
        if (employeeCodeExists)
            return null;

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
            Department = employee.Department,
            FullName = employee.FullName,
            IsActive = employee.IsActive,
        };
    }

    public async Task<bool> DeleteByIdAsync(int id)
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null)
            return false;

        _employeeRepository.Remove(employee);
        await _employeeRepository.SaveChangesAsync();
        return true;
    }

    public async Task<UpdateEmployeeResult> UpdateEmployeeAsync(
        UpdateEmployeeRequest request,
        int id
    )
    {
        Employee? employee = await _employeeRepository.GetByIdAsync(id);
        if (employee is null)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.NotFound };
        }

        bool employeeCodeExists = await _employeeRepository.ExistEmployeeCodeAsync(
            request.EmployeeCode,
            id
        );
        if (employeeCodeExists)
        {
            return new UpdateEmployeeResult { Status = UpdateEmployeeStatus.DuplicateEmployeeCode };
        }

        employee.EmployeeCode = request.EmployeeCode;
        employee.Department = request.Department;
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
                IsActive = employee.IsActive,
            },
        };
    }

    public async Task<PagedResult<EmployeeResponse>> GetPageResultAsync(
        EmployeeQueryRequest request
    )
    {
        EmployeeQueryOptions options = new()
        {
            Descending = request.SortDir.Equals("desc", StringComparison.OrdinalIgnoreCase),
            Page = request.Page,
            PageSize = request.PageSize,
            Search = request.Search,
            SortBy = request.SortBy,
        };

        PagedResult<Employee> result = await _employeeRepository.PagedResultAsync(options);
        List<EmployeeResponse> employees =
        [
            .. result.Items.Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                Department = e.Department,
                FullName = e.FullName,
                IsActive = e.IsActive,
            }),
        ];

        return new PagedResult<EmployeeResponse>
        {
            Items = employees,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}
