using System;

namespace workshop20_jwt_authentication.Options;

public class JwtSettings
{
    public string Issuer {get; init;} = string.Empty;

    public string Audience {get; init;} = string.Empty;

    public string Key {get; init;} = string.Empty;

    public int ExpirationMinutes {get; init;}
}
