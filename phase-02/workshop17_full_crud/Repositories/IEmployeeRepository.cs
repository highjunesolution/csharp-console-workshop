using System;
using workshop17_full_crud.Models;

namespace workshop17_full_crud.Repositories;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<bool> ExistsByEmployeeCodeAsync(string employeeCode, int? excludeId = null);

    Task AddAsync(Employee employee);

    Task SaveChangesAsync();

    void Remove(Employee employee);
}
