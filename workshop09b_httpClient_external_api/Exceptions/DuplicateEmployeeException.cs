using System;

namespace workshop09b_httpClient_external_api.Exceptions;

public class DuplicateEmployeeException : Exception
{
    public DuplicateEmployeeException(string employeeCode) : base($"Duplicate employee '{employeeCode}'")
    {
        
    }
}
