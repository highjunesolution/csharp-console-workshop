using System;

namespace workshop08_exception.Exceptions;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(string employeeCode) : base($"Employee code '{employeeCode}' was not found.")
    {
        
    }
}
