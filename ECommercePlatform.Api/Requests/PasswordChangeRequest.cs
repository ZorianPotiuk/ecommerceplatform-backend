namespace ECommercePlatform.Api.Requests;

public record AdminPasswordChangeRequest(Guid UserId, string Password);

public record PasswordChangeRequest(string OldPassword , string NewPassword);