using System;
using workshop21_authorization_role.Common;
using workshop21_authorization_role.Dtos.Employee;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();

    Task<EmployeeResponse?> GetByIdAsync(int id);

    Task<EmployeeResponse?> CreateEmployeeAsync(CreateEmployeeRequest request);

    Task<bool> DeleteByIdAsync(int id);

    Task<UpdateEmployeeResult> UpdateEmployeeAsync(UpdateEmployeeRequest request, int id);

    Task<PagedResult<EmployeeResponse>> GetPageResultAsync(EmployeeQueryRequest request);

}
