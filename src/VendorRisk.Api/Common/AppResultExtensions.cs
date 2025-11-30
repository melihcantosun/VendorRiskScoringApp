using Microsoft.AspNetCore.Mvc;
using VendorRisk.Application.Common;
using VendorRisk.Domain.Common;

namespace VendorRisk.Api.Common;

public static class AppResultExtensions
{
    public static IActionResult ToActionResult<T>(
        this AppResult<T> result,
        ControllerBase controller)
    {
        if (result.Success)
            return controller.Ok(result);

        return result.ErrorCode switch
        {
            ErrorCodes.ValidationError => controller.BadRequest(result),
            ErrorCodes.DomainError => controller.BadRequest(result),
            ErrorCodes.DbError => controller.StatusCode(500, result),
            ErrorCodes.VendorNotFound => controller.NotFound(result),

            ErrorCodes.RiskEvaluationFailed => controller.BadRequest(result),
            ErrorCodes.VendorCreateFailed => controller.BadRequest(result),
            ErrorCodes.ProfileInvalid => controller.BadRequest(result),

            _ => controller.BadRequest(result)
        };
    }

    public static IActionResult ToActionResult(
        this AppResult result,
        ControllerBase controller)
    {
        if (result.Success)
            return controller.Ok(result);

        return result.ErrorCode switch
        {
            ErrorCodes.ValidationError => controller.BadRequest(result),
            ErrorCodes.DomainError => controller.BadRequest(result),
            ErrorCodes.DbError => controller.StatusCode(500, result),
            ErrorCodes.VendorNotFound => controller.NotFound(result),

            _ => controller.BadRequest(result)
        };
    }
}
