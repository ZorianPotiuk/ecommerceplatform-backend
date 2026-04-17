namespace ECommercePlatform.Logic.Dtos;

public class PasswordChangeDto
{
    public Guid UserId { get; init; }
    public required string  OldPassword { get; init; } 
    public required string NewPassword{ get; init; } 
}