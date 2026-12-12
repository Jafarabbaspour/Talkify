namespace TalkifySite;

public class ExceptionHandlerMiddleware(
    ILogger<ExceptionHandlerMiddleware> logger,
    RequestDelegate requestDelegate)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {

        try
        {
            await requestDelegate(httpContext);
        }
        catch (Exception ex)
        {

            var errorId = Guid.NewGuid();

            logger.LogError(ex, $"error happened while running : {ex.Message}");

            throw;
        }
    }

}