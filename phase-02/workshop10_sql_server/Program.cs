using Microsoft.Data.SqlClient;
using workshop10_sql_server.Data;
using workshop10_sql_server.Models;

string connectionString =
    @"Server=.\SQLEXPRESS;Database=CSharpWorkshop;Trusted_Connection=True;TrustServerCertificate=True;";


// try
// {
// await using SqlConnection connection = new(connectionString);
//     await connection.OpenAsync();
//     Console.WriteLine("DB Connected");
//     Console.WriteLine($"Database : {connection.Database}");
// }
// catch (SqlException ex)
// {
//     Console.WriteLine("Cann't connect to SQL Server.");
//     Console.WriteLine(ex.Message);
// }

EmployeeDataAccess dataAccess = new(connectionString);
try
{
    List<Employee> employees = await dataAccess.GetAllAsync();
    Console.Clear();
    Console.WriteLine("========= Employee List from DB");
    foreach (var item in employees)
    {
        string active = item.IsActive ? "Active" : "Inactive";
        Console.WriteLine(
            $"{item.Id} | {item.EmployeeCode} | {item.FullName} | {item.Department ?? "-"} | {active}"
        );
    }
    Console.WriteLine($"Total: {employees.Count}");
}
catch (SqlException ex)
{
    Console.Clear();
    Console.WriteLine("A Database error occurred.");
    Console.WriteLine(ex.Message);
}
