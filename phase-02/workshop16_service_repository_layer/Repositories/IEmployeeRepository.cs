using System;
using workshop16_service_repository_layer.Models;

namespace workshop16_service_repository_layer.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistsByEmployeeCodeAsync(string emplyeeCode);

    Task AddAsync(Employee employee);

    Task SaveChangesAsync();
}
