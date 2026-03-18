namespace ECommercePlatform.Api.Response;

public sealed record SuccessResponse<T>(T? Data);

public sealed record ErrorResponse(Dictionary<string, List<string>> Errors);
