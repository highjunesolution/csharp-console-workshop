using System;
using workshop20_jwt_authentication.Common;
using workshop20_jwt_authentication.Dtos.Employee;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();

    Task<EmployeeResponse?> GetByIdAsync(int id);

    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);

    Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request);

    Task<bool> DeleteByIdAsync(int id);

    Task<PageResult<EmployeeResponse>> GetPageAsync(EmployeeQueryRequest request);
}
