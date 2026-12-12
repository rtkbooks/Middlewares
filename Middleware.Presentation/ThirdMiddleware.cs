namespace Middleware.Presentation;

public class ThirdMiddleware(RequestDelegate _next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("3. Before next");
        await _next(context);
        Console.WriteLine("3. After next");
    }
}