using Microsoft.AspNetCore.Routing;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Map("map1", async(context) =>
{
    await context.Response.WriteAsync("Map 1");

});

app.Map("map2", async (context) =>
{
   await context.Response.WriteAsync("Map 2");
});

app.MapGet("map3", async (context) =>
{
    await context.Response.WriteAsync("Map 3");
});

app.MapPost("map4", async (context) =>
{
    await context.Response.WriteAsync("Map 4");
});

//e.g., the url is like: files/god.txt
app.Map("files/{filename}.{extension}", async (context) =>
{   
    //In .Net8 and latter if you want to accept null values then we use '?' in the suffix of data type.
    string? filename = Convert.ToString(context.Request.RouteValues["filename"]);
    string? extension = Convert.ToString(context.Request.RouteValues["extension"]);
    await context.Response.WriteAsync($"In the files {filename}-{extension}");

    //Why do we use string? here?

    //Because RouteValues["filename"] may return: A string OR null(if the route parameter does not exist)

    //Convert.ToString() also returns null when input is null.
});

//Here I have set a default parameter value as Dripta, which can be changed when we run the app and change Employeename value in the browser itself.
//Also, here doing route contraints like length(4,7), means if the length of the Employeename must greater than 4 and less than 7.
app.Map("employee/profiles/{EmployeeName:length(4,7)=Dripta}", async (context) =>
{
    string? employee = Convert.ToString(context.Request.RouteValues["EmployeeNmae"]);
    await context.Response.WriteAsync($"Employeename is {employee}");
});

//id? is called optional parameter and '?' is used so that if any value is not provided to the parameter(in the browser) while running the application then it returns null.
app.Map("product/details/{id?}", async (context) => {
    if (context.Request.RouteValues.ContainsKey("id"))
    {
        int id = Convert.ToInt32(context.Request.RouteValues["id"]);

    }
    else
    {
        await context.Response.WriteAsync("Product Details -id not supplied");
    }
});


//Route constraints. Like int, bool, string, datetime. So below is hte example of Route constraints.
app.Map("daily-digest-report/{reportdate:datetime}", async (context) => {
    DateTime ReportDateTime = Convert.ToDateTime(context.Request.RouteValues["reportdate"]);
    await context.Response.WriteAsync($"The daily digest report time is {ReportDateTime.ToShortDateString()}");//ToShortDateString removes the 00:00:00 hrs after the date
});

//Using Regex for quaterly sales-report. sales-report/2025/apr
app.Map("sales-report/{year:int:min(1990)}/{month:regex(^(apr|jul|oct|jan)$)}",  async(context) =>
{
    int year = Convert.ToInt32(context.Request.RouteValues["year"]);
    string? month = Convert.ToString(context.Request.RouteValues["month"]);
    await context.Response.WriteAsync($"Sale report-{month}-{year}");

});


//It will execute when the incoming request URL doesn't match with any of the routes mentioned above.
app.MapFallback(async (context) => {
    await context.Response.WriteAsync($"Request received at{context.Request.Path}");
});

app.Run();
