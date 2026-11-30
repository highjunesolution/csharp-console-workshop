using System;
using workshop09_task_async_await.Models;

namespace workshop09_task_async_await.Services;

public interface IEmployeeService
{
    Task AddAsync(Employee employee);
    Task<Employee?> FindByCodeAsync(string employeeCode);
    Task<IReadOnlyList<Employee>> GetAllAsync();
    Task RemoveAsync(string employeeCode);
}
