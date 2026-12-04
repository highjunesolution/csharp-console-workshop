using System;
using workshop18_search_sort_pagination.Common;
using workshop18_search_sort_pagination.Dtos.Employee;
using workshop18_search_sort_pagination.Services.Results;

namespace workshop18_search_sort_pagination.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetEmployeesAsync();

    Task<EmployeeResponse?> GetEmployeeByIdAsync(int id);

    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);

    Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request);

    Task<bool> DeleteByIdAsync(int id);

    Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeQueryRequest request);
}
