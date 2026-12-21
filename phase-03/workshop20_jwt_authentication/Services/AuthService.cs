using System;
using Microsoft.AspNetCore.Identity;
using workshop20_jwt_authentication.Dtos.Auth;
using workshop20_jwt_authentication.Models;
using workshop20_jwt_authentication.Repositories;
using workshop20_jwt_authentication.Services.Results;

namespace workshop20_jwt_authentication.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher<AppUser> _passwordHasher;

    public AuthService(IAuthRepository authRepository, IPasswordHasher<AppUser> passwordHasher)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request)
    {
        var user = await _authRepository.GetByUsernameAsync(request.Username);

        if (user is not null)
        {
            return null;
        }

        var newUser = new AppUser { Username = request.Username };
        var passwordHash = _passwordHasher.HashPassword(newUser, request.Password);
        newUser.PasswordHash = passwordHash;

        _authRepository.Add(newUser);
        await _authRepository.SaveChangesAsync();
        return new AuthResponse
        {
            UserId = newUser.Id,
            Username = newUser.Username,
            Message = "New user created!"
        };
    }

    public async Task<LoginAuthResult> LoginAsync(LoginRequest request)
    {
        var user = await _authRepository.GetByUsernameAsync(request.Username);
        if(user is null)
        {
            return new LoginAuthResult
            {
                Status = LoginAuthStatus.UserNotFound
            };
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if(result == PasswordVerificationResult.Failed)
        {
            return new LoginAuthResult
            {
                Status = LoginAuthStatus.InvalidCredential,
            };
        }

        if(result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var newPasswordHash = _passwordHasher.HashPassword(user, request.Password);
            user.PasswordHash = newPasswordHash;

            await _authRepository.SaveChangesAsync();
        }

        return new LoginAuthResult
        {
            Status = LoginAuthStatus.Success,
            User = new AuthResponse
            {
                UserId = user.Id,
                Message = "Login successfuly",
                Username = user.Username
            }
        };
    }
}
