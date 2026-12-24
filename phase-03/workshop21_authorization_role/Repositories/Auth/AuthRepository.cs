using System;
using Microsoft.EntityFrameworkCore;
using workshop21_authorization_role.Data;
using workshop21_authorization_role.Models;

namespace workshop21_authorization_role.Repositories.Auth;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _db;

    public AuthRepository(AppDbContext db)
    {
        _db = db;
    }


    public async Task<AppUser?> GetbyUsernameAsync(string username)
    {
        return await _db.AppUsers.FirstOrDefaultAsync(u=>u.Username == username);
    }

    public void Add(AppUser user)
    {
        _db.AppUsers.Add(user);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }

    public async Task<AppUser?> GetByIdAsync(int id)
    {
        AppUser? user = await _db.AppUsers.AsNoTracking().FirstOrDefaultAsync(e=>e.Id== id);
        return user;
    }
}
