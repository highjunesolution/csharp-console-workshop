using System;
using Microsoft.EntityFrameworkCore;
using workshop20_jwt_authentication.Data;
using workshop20_jwt_authentication.Models;

namespace workshop20_jwt_authentication.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _db;

    public AuthRepository(AppDbContext db)
    {
        _db = db;
    }
    
    public async Task<AppUser?> GetByUsernameAsync(string username)
    {
        var user = await _db.AppUsers.FirstOrDefaultAsync(e=>e.Username == username);

        return user;
    }

    public void Add(AppUser user)
    {
        _db.AppUsers.Add(user);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}
