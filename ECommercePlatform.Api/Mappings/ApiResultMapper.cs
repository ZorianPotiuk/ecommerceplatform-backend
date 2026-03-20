using ECommercePlatform.Api.Response;
using ECommercePlatform.Logic.Dtos;
using ECommercePlatform.Logic.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ECommercePlatform.Api.Mappings;

public static class ApiResultMapper
{
    public static IActionResult ToActionResult<T>(ControllerBase controller, ApplicationResultDto<T> result)
    {
        var statusCode = StatusCodeMapper.ToStatusCode(result.Status);

        if (result.IsSuccess)
        {
            if (result.Status == ResultStatus.SuccessNoContent)
            {
                return controller.StatusCode(statusCode);
            }

            return controller.StatusCode(statusCode, new SuccessResponse<T>(result.Value));
        }

        return controller.StatusCode(statusCode, new ErrorResponse(result.Errors ?? []));
    }
}