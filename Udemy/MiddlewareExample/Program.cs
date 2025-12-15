using MiddlewareExample.CustomMiddleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<MyCustomMiddleware>();
var app = builder.Build();

//Middleware-1
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Middleware1");
    await next(context);
});

//Middleware-2
//app.Use(async (HttpContext context, RequestDelegate next) =>
//{
//    await context.Response.WriteAsync("Hello Again");
//    await next(context);
//});

app.HelloCustomMiddleware(); //For adding a custom middleware class or a middleware class we use app.UseMiddleware<T>()

//Middleware-3
app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("middleware3");
});
