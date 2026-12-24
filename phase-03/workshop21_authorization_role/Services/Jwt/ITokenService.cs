using System;
using workshop21_authorization_role.Models;

namespace workshop21_authorization_role.Services.Jwt;

public interface ITokenService
{
    string CreateAccessToken(AppUser user);
}
