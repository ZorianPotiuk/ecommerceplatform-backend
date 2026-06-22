namespace ECommercePlatform.Logic.Enums;

public enum ResultStatus
{
    SuccessOk = 0,
    SuccessCreated = 1,
    SuccessNoContent = 2,

    ValidationError = 10,
    Unauthorized = 11,
    Forbidden = 12,
    NotFound = 13,
    Conflict = 14,

    ServerError = 50,
    
    ServiceUnavailable = 53
}