using CustomerLeadManagerModels.DTO;

namespace CustomerLeadManagerAPI.Middleware
{
    /// <summary>Logs unexpected errors and answers with the same response shape as the rest of the API.</summary>
    public class ExceptionHandling(RequestDelegate next, ILogger<ExceptionHandling> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception exception) when (!context.Response.HasStarted)
            {
                logger.LogError(exception, "Unhandled exception occurred");

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(ApiResponse<string>.Fail("An unexpected error occurred"));
            }
        }
    }
}
