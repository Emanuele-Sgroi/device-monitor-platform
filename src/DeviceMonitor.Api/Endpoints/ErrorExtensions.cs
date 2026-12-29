using DeviceMonitor.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace DeviceMonitor.Api.Endpoints;

public static class ErrorExtensions
{
    public static IResult ToProblem(this Error error)
    {
        var statusCode = error.Type switch
        {
            ErrorType.Invalid => 400,
            ErrorType.Conflict => 409,
            _ => 500
        };
        
        return Results.Problem(detail: error.Message, statusCode: statusCode);
    }
}