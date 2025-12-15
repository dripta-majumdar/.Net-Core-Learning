using AIS140GPS;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddScoped<ImportService>();
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<IDemoService, DemoServiceOne>();
builder.Services.AddScoped<IPractice, DemoServiceOne>();
var app = builder.Build();
app.Run();
