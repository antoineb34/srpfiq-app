using System.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.WebUtilities;

namespace SRPFIQ_Api.Filters
{
    public sealed class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext ctx)
        {
            var ex = ctx.Exception;

            var status =
                ex is ArgumentException ? StatusCodes.Status400BadRequest :
                ex is UnauthorizedAccessException ? StatusCodes.Status401Unauthorized :
                ex is SecurityException ? StatusCodes.Status403Forbidden :
                ex is KeyNotFoundException ? StatusCodes.Status404NotFound :
                StatusCodes.Status500InternalServerError;

            var problem = new ProblemDetails
            {
                Title = ReasonPhrases.GetReasonPhrase(status),
                Status = status,
                Detail = status == StatusCodes.Status500InternalServerError ? "An internal error occurred." : null,
                Instance = ctx.HttpContext.Request.Path
            };

            problem.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;


            // Temporary easier for dev
            //***************************************************
            problem.Extensions["exception"] = new
            {
                type = ex.GetType().FullName,
                message = ex.Message,
                inner = ex.InnerException == null ? null : new
                {
                    type = ex.InnerException.GetType().FullName,
                    message = ex.InnerException.Message
                }
            };
            //***************************************************

            ctx.Result = new ObjectResult(problem) { StatusCode = status };
            ctx.ExceptionHandled = true;
        }
    }
}