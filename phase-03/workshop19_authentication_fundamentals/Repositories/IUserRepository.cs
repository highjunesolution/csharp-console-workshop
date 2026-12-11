using System;
using workshop19_authentication_fundamentals.Models;

namespace workshop19_authentication_fundamentals.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByUsernameAsync(string username);

    void Add(AppUser user);

    Task SaveChangesAsync();
}
