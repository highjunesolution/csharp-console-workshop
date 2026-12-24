using System;

namespace workshop21_authorization_role.Authorization;

public static class RolePermission
{
    public static IReadOnlyList<string> GetForRole(string role)
    {
        return role switch
        {
            AppRoles.Admin => new[]
            {
              AppPermission.EmployeesRead,
              AppPermission.EmployeeCreate,
              AppPermission.EmployeesUpdate,
              AppPermission.EmployeesDelete
            },

            AppRoles.HR => new[]
            {
                AppPermission.EmployeesRead,
                AppPermission.EmployeeCreate,
                AppPermission.EmployeesUpdate,
            },

            AppRoles.Employee => new[]
            {
                AppPermission.EmployeesRead
            },

            _ => Array.Empty<string>()
        };
    }
}
