using ECommercePlatform.Core.Enums;

namespace ECommercePlatform.Api.Auth;

public static class AppRoles
{
    public const string Customer = nameof(Role.Customer);
    public const string Employee = nameof(Role.Employee);
    public const string Administrator = nameof(Role.Administrator);
    public const string InActive = nameof(Role.InActive);
}