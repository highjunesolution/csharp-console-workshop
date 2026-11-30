using System;

namespace workshop09b_httpClient_external_api.Exceptions;

public class EmployeeNotFoundException : Exception
{
    public EmployeeNotFoundException(string employeeCode) : base($"Employee code not found {employeeCode}")
    {
        
    }
}
