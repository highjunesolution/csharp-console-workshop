using System;

namespace workshop09_task_async_await.Exceptions;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(string employeeCode) : base($"Employee code '{employeeCode}' not found")
    {
        
    }
}
