namespace ECommercePlatform.Infrastructure.Services.Jwt;

public class JwtOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public int ExpireHours { get; set; }
}