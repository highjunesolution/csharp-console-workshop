using System;
using workshop17_full_crud.Dtos.Employee;
using workshop17_full_crud.Services.Results;

namespace workshop17_full_crud.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();

    Task<EmployeeResponse?> GetByIdAsync(int id);

    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);

    Task<UpdateEmployeeResult> UpdateAsync(int id, UpdateEmployeeRequest request);

    Task<bool> DeleteAsync(int id);
}
