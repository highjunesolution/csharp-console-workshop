using System;
using workshop19_authentication_fundamentals.Common;
using workshop19_authentication_fundamentals.Dtos;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();

    Task<EmployeeResponse?> GetByIdAsync(int id);

    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);

    Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request);

    Task<bool> DeleteByIdAsync(int id);

    Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeQueryRequest request);
}
