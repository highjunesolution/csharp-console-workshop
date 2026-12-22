using System;
using workshop20_jwt_authentication.Models;

namespace workshop20_jwt_authentication.Repositories;

public interface IAuthRepository
{
    Task<AppUser?> GetByUsernameAsync(string username);

    void Add(AppUser user);

    Task SaveChangesAsync();
}
