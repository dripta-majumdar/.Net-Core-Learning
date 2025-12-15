var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async (HttpContext context) =>
{
    //string path = context.Request.Path;
    //string method = context.Request.Method;

    context.Response.Headers["content-type"] = "text/html";
    //context.Response.StatusCode = 500;
    //await context.Response.WriteAsync("Hello");
    //await context.Response.WriteAsync("World!");
    if (context.Request.Method == "GET")
    {
        if (context.Request.Headers.ContainsKey("AuthorizationKey"))
        {
            string auth = context.Request.Headers["AuthorizationKey"];
            await context.Response.WriteAsync($"Auth: {auth}");

        }
    }
});



app.Run();
