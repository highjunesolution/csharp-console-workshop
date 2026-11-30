using System;

namespace workshop08b_nullable_file_json.Exceptions;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(string employeeCode) : base($"Employee code '{employeeCode}' not found ")
    {
        
    }
}
