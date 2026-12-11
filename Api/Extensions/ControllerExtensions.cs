using Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Api.Extensions
{
    public static class ControllerExtensions
    {
        public static IActionResult ToProblemDetails(this ControllerBase controller, Error error)
        {
            int statusCodes = error.Type.ToStatusCode();
            ProblemDetails problemDetails = new ProblemDetails
            {
                Title = error.Message,
                Status = statusCodes,
                Type = $"https://httpstatuses.io/{statusCodes}"
            };
            problemDetails.Extensions["code"] = error.Code;
            problemDetails.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;

            if (error.Type == ErrorType.Validation && error.Errors is not null)
            {
                problemDetails.Extensions["errors"] = error.Errors;
            }

            return new ObjectResult(problemDetails)
            {
                StatusCode = statusCodes,
                ContentTypes = { "application/problem+json" }
            };
        }
    }
}
