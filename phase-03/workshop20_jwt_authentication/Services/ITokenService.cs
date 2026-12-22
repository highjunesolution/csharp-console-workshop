using System;
using workshop20_jwt_authentication.Models;

namespace workshop20_jwt_authentication.Services;

public interface ITokenService
{
    string CreateAccessToken(AppUser user);
}
