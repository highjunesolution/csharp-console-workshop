using System;
using Microsoft.Data.SqlClient;
using workshop10_sql_server.Models;

namespace workshop10_sql_server.Data;

public class EmployeeDataAccess
{
    private readonly string _connectionString;

    public EmployeeDataAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        // 1. สร้าง List<Employee>
        var employees = new List<Employee>();

        // 2. เขียน SELECT SQL
        const string sql = """
                SELECT * 
                FROM Employees
                ORDER BY Id
            """;

        // 3. สร้าง SqlConnection
        await using SqlConnection connection = new SqlConnection(_connectionString);

        // 4. OpenAsync()
        await connection.OpenAsync();

        // 5. สร้าง SqlCommand
        await using SqlCommand command = new SqlCommand(sql, connection);

        // 6. ExecuteReaderAsync()
        await using var reader = await command.ExecuteReaderAsync();

        // 7. while ReadAsync()
        while (await reader.ReadAsync())
        {
            // 8. Mapping Row → Employee
            Employee employee = new Employee
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                EmployeeCode = reader.GetString(reader.GetOrdinal("EmployeeCode")),
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                Department = reader.IsDBNull(reader.GetOrdinal("Department"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Department")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            };

            // 9. Add Employee ลง List
            employees.Add(employee);
        }

        // 10. return List
        return employees;
    }
}
