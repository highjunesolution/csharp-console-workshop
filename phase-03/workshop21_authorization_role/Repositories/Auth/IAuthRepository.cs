using System;
using workshop21_authorization_role.Models;

namespace workshop21_authorization_role.Repositories.Auth;

public interface IAuthRepository
{
    Task<AppUser?> GetbyUsernameAsync(string username);

    void Add(AppUser user);

    Task SaveChangesAsync();

    Task<AppUser?> GetByIdAsync(int id);
}
