using System;
using workshop08b_nullable_file_json.Models;

namespace workshop08b_nullable_file_json.Services;

public interface IEmployeeFileService
{
    Task SaveAsync(List<EmployeeRecord> employees);
    Task<List<EmployeeRecord>> LoadAsync();
}
