
namespace MiddlewareExample.CustomMiddleware
{
    public class MyCustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("Hello from MyCustomMiddleware before next-Middleware2.\n");
            await next(context);
            await context.Response.WriteAsync("Hello from MyCustomMiddleware after next- Ends here.\n");
        }
    }
}
