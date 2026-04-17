namespace ECommercePlatform.Api.Requests;

public record AdminPasswordChangeRequest(Guid UserId, string Password);

public record PasswordChangeRequest(string Password , string NewPassword);