using System;
using Microsoft.AspNetCore.Identity;
using workshop19_authentication_fundamentals.Dtos.Auth;
using workshop19_authentication_fundamentals.Models;
using workshop19_authentication_fundamentals.Repositories;
using workshop19_authentication_fundamentals.Services.Results;

namespace workshop19_authentication_fundamentals.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<AppUser> _passwordHasher;

    public AuthService(IUserRepository userRepository, IPasswordHasher<AppUser> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginAuthResult> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user is null || !user.IsActive)
        {
            return new LoginAuthResult { Status = LoginAuthStatus.UserNotFound };
        }

        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
        {
            return new LoginAuthResult { Status = LoginAuthStatus.InvalidCredential };
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            // TODO: Generate new Password Hash
            var newPasswordHash = _passwordHasher.HashPassword(user, request.Password);

            // TODO: Update user.PasswordHash
            user.PasswordHash = newPasswordHash;

            // TODO: Save changes
            await _userRepository.SaveChangesAsync();
        }

        return new LoginAuthResult
        {
            Status = LoginAuthStatus.Success,
            AuthResponse = new AuthResponse
            {
                UserId = user.Id,
                Username = user.Username,
                Message = "Login success",
            },
        };
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user is not null)
        {
            return null;
        }

        AppUser newUser = new() { Username = request.Username };

        string passwordHash = _passwordHasher.HashPassword(newUser, request.Password);

        newUser.PasswordHash = passwordHash;

        _userRepository.Add(newUser);
        await _userRepository.SaveChangesAsync();

        return new AuthResponse
        {
            UserId = newUser.Id,
            Username = newUser.Username,
            Message = "New user created",
        };
    }
}
