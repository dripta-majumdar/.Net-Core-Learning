var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); //This AddControllers() method registers the necessary services for using controllers in the application. 
var app = builder.Build();

app.UseStaticFiles();//This UseStaticFiles() method enables the application to serve static files (like HTML, CSS, JS, images, etc.) from the wwwroot folder by default.
app.MapControllers(); //This MapControllers() method maps the controller routes to the application, enabling it to handle incoming HTTP requests directed at the controllers.
app.Run();
