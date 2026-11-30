using System;
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

public interface IEmployeeService
{
    Task AddAsync(Employee employee);
    Task<Employee?> FindByCodeAsync(string employeeCode);
    Task<IReadOnlyList<Employee>> GetAllAsync();
    Task RemoveAsync(string employeeCode);
}
