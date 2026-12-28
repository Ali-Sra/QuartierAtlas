public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (ArgumentException) when (!context.Response.HasStarted)
        {
            await Results.Problem(statusCode:400, title:"Ungültige Parameter").ExecuteAsync(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            logger.LogError(ex, "Fehler beim Abruf");
            await Results.Problem(statusCode:500, title:"Interner Fehler").ExecuteAsync(context);
        }
    }
}
