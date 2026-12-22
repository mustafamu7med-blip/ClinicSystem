using Microsoft.AspNetCore.Diagnostics;

namespace ClinicSystem.Exceptions
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is not AppException)
                logger.LogError(exception, "Unhandled exception while processing {RequestPath}", httpContext.Request.Path);

            var result = exception is AppException appException ?
                         Results.Problem(statusCode: appException.StatusCode, detail: appException.Message, instance: httpContext.Request.Path)
                         :
                         Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: ("unexpected error") , instance:httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}
