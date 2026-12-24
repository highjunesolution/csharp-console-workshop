using System;
using Microsoft.AspNetCore.Identity;
using workshop21_authorization_role.Authorization;
using workshop21_authorization_role.Dtos.Auth;
using workshop21_authorization_role.Models;
using workshop21_authorization_role.Repositories.Auth;
using workshop21_authorization_role.Services.Jwt;
using workshop21_authorization_role.Services.Results;

namespace workshop21_authorization_role.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordHasher<AppUser> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IAuthRepository authRepository, IPasswordHasher<AppUser> passwordHasher, ITokenService tokenService)
    {
        _authRepository = authRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterAuthRequest request)
    {
        AppUser? existsUsername = await _authRepository.GetbyUsernameAsync(request.Username);
        if(existsUsername is not null) return null;

        AppUser user = new()
        {
            Username = request.Username,
            Role = AppRoles.Employee
        };

        string passwordHash = _passwordHasher.HashPassword(user, request.Password);
        user.PasswordHash = passwordHash;
        _authRepository.Add(user);
        await _authRepository.SaveChangesAsync();

        return new AuthResponse
        {
            UserId = user.Id,
            Username = user.Username
        };

    }

    public async Task<LoginAuthResult> LoginAsync(LoginAuthRequest request)
    {
        AppUser? user = await _authRepository.GetbyUsernameAsync(request.Username);
        if(user is null || !user.IsActive) return new LoginAuthResult
        {
            Status = LoginAuthStatus.Notfound
        };

        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if(result == PasswordVerificationResult.Failed)
        {
            return new LoginAuthResult
            {
                Status = LoginAuthStatus.InvalidCredential
            };
        }

        if(result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            string newPasswordHash = _passwordHasher.HashPassword(user, request.Password);
            user.PasswordHash = newPasswordHash;
            await _authRepository.SaveChangesAsync();
        }

        string token = _tokenService.CreateAccessToken(user);

        return new LoginAuthResult
        {
            Status = LoginAuthStatus.Success,
            User = new LoginResponse
            {
                UserId = user.Id,
                Username = user.Username,
                AccessToken = token
            }
        };
    }
}
