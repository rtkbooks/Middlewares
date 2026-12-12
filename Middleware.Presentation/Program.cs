using Middleware.Presentation;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<SecondMiddleware>();
app.UseMiddleware<ThirdMiddleware>();

app.MapGet("/", () => "Hello from ASP.NET Core!");

app.Run();
