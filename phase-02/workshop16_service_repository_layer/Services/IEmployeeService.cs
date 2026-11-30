using System;
using workshop16_service_repository_layer.Dtos.Employee;

namespace workshop16_service_repository_layer.Services;

public interface IEmployeeService
{
    Task<List<EmployeeResponse>> GetAllAsync();

    Task<EmployeeResponse?> GetByIdAsync(int id);

    Task<EmployeeResponse?> CreateAsync(CreateEmployeeRequest request);
}