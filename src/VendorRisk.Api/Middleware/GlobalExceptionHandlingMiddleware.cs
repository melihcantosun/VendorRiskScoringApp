using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System.Net;
using VendorRisk.Application.Common;
using VendorRisk.Domain.Common;
using Serilog.Context;

namespace VendorRisk.Api.Middleware;

public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next, 
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            using (LogContext.PushProperty("ExceptionType", ex.GetType().Name))
            {
                _logger.LogWarning(ex,
                    "UNHANDLED_EXCEPTION | {CorrelationId} | {Path}",
                    context.TraceIdentifier,
                    context.Request.Path);
            }

            var errors = ex.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}");

            var response = AppResult.Fail(
                errorCode: ErrorCodes.ValidationError,
                errorMessage: string.Join("; ", errors)
            );

            await WriteJson(context, HttpStatusCode.BadRequest, response);
        }
        catch (DomainException ex)
        {
            using (LogContext.PushProperty("ExceptionType", ex.GetType().Name))
            {
                _logger.LogWarning(ex,
                    "UNHANDLED_EXCEPTION | {CorrelationId} | {Path}",
                    context.TraceIdentifier,
                    context.Request.Path);
            }

            var response = AppResult.Fail(
                errorCode: ErrorCodes.DomainError,
                errorMessage: ex.Message ?? ErrorMessages.DomainErrorOccurred
            );

            await WriteJson(context, HttpStatusCode.BadRequest, response);
        }
        catch (DbUpdateException ex)
        {
            using (LogContext.PushProperty("ExceptionType", ex.GetType().Name))
            {
                _logger.LogError(ex,
                    "UNHANDLED_EXCEPTION | {CorrelationId} | {Path}",
                    context.TraceIdentifier,
                    context.Request.Path);
            }

            var response = AppResult.Fail(
                errorCode: ErrorCodes.DbError,
                errorMessage: ErrorMessages.DatabaseOperationFailed
            );

            await WriteJson(context, HttpStatusCode.InternalServerError, response);
        }
        catch (Exception ex)
        {
            using (LogContext.PushProperty("ExceptionType", ex.GetType().Name))
            {
                _logger.LogError(ex,
                    "UNHANDLED_EXCEPTION | {CorrelationId} | {Path}",
                    context.TraceIdentifier,
                    context.Request.Path);
            }

            var response = AppResult.Fail(
                errorCode: ErrorCodes.UnexpectedError,
                errorMessage: ErrorMessages.UnexpectedError
            );

            await WriteJson(context, HttpStatusCode.InternalServerError, response);
        }
    }

    private static async Task WriteJson(
        HttpContext context,
        HttpStatusCode status,
        object body)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        await context.Response.WriteAsJsonAsync(body);
    }
}
