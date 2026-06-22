using ECommercePlatform.Logic.Enums;

namespace ECommercePlatform.Api.Mappings;

public static class StatusCodeMapper
{
    public static int ToStatusCode(ResultStatus status) =>
    status switch
    {
        ResultStatus.SuccessOk => StatusCodes.Status200OK,
        ResultStatus.SuccessCreated => StatusCodes.Status201Created,
        ResultStatus.SuccessNoContent => StatusCodes.Status204NoContent,
        ResultStatus.ValidationError => StatusCodes.Status400BadRequest,
        ResultStatus.Unauthorized => StatusCodes.Status401Unauthorized,
        ResultStatus.Forbidden => StatusCodes.Status403Forbidden,
        ResultStatus.NotFound => StatusCodes.Status404NotFound,
        ResultStatus.Conflict => StatusCodes.Status409Conflict,
        ResultStatus.ServiceUnavailable => StatusCodes.Status503ServiceUnavailable,

        _ => StatusCodes.Status500InternalServerError
    };
}

