using ECommercePlatform.Core.Enums;
using ECommercePlatform.DbAccess.Entities.Auxiliary;

namespace ECommercePlatform.DbAccess.Entities.Main;
public sealed class UserEntity
{
    public const string TableName = "Users";

    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public Role UserRole { get; set; }
    public bool IsActive { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public AddressEntity? DeliveryAddressEntity { get; set; }
}