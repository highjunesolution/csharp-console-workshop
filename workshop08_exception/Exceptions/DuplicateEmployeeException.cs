using System;

namespace workshop08_exception.Exceptions;

public class DuplicateEmployeeException : Exception // inheritance
{
    public DuplicateEmployeeException(string employeeCode) : base($"Employee Code '{employeeCode}' already exists.")
    {
        
    }
}

// result 
// DuplicateEmployeeException IS AN Exception
