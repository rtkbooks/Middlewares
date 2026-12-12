namespace Middleware.Presentation;

public class SecondMiddleware(RequestDelegate _next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine("2. Before next");
        await _next(context);
        Console.WriteLine("2. After next");
    }
}