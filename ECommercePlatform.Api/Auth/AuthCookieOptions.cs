namespace ECommercePlatform.Api.Auth;

public sealed class AuthCookieOptions
{
    public const string SectionName = "AuthCookie";

    public bool Secure { get; set; } = true;
    public SameSiteMode SameSite { get; set; } = SameSiteMode.None;
    public int ExpireHours { get; set; } = 4;
}