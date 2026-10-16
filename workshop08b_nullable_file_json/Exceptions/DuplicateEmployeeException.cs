using System;

namespace workshop08b_nullable_file_json.Exceptions;

public class DuplicateEmployeeException : Exception
{
    public DuplicateEmployeeException(string employeeCode) : base($"Employee code '{employeeCode}' already exists!")
    {
        
    }
}
