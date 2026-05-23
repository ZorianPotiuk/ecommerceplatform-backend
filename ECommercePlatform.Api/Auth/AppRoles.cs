using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Api.Auth;

public static class AppRoles
{
    public const string Customer = nameof(Role.Customer);
    public const string Employer = nameof(Role.Employer);
    public const string Administrator = nameof(Role.Administrator);
}