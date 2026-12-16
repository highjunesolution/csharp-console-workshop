using System;
using Microsoft.EntityFrameworkCore;
using workshop19_authentication_fundamentals.Data;
using workshop19_authentication_fundamentals.Models;

namespace workshop19_authentication_fundamentals.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public void Add(AppUser user)
    {
        _db.AppUsers.Add(user);
    }

    public async Task<AppUser?> GetByUsernameAsync(string username)
    {
        var user = await _db.AppUsers.FirstOrDefaultAsync(e=>e.Username == username);
        return user; 
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
