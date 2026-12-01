using Microsoft.AspNetCore.Mvc;
using PersonalFinanceAPI.Common;

namespace PersonalFinanceAPI.Extensions;

public static class ServiceResultExtensions
{
    public static ObjectResult ToProblem(this ControllerBase controller, ServiceResult result)
    {
        var statusCode = result.Error switch
        {
            ServiceError.NotFound => StatusCodes.Status404NotFound,
            ServiceError.Conflict => StatusCodes.Status409Conflict,
            ServiceError.Validation => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.Problem(detail: result.Message, statusCode: statusCode);
    }
}