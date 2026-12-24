using System;

namespace workshop21_authorization_role.Options;

public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public int ExpirationMinutes { get; set; }
}
