using System;

namespace workshop09_task_async_await.Exceptions;

public class DuplicateEmployeeException : Exception
{
    public DuplicateEmployeeException(string employeeCode) : base($"Employee code '{employeeCode}' already exists")
    {
        
    }
}
