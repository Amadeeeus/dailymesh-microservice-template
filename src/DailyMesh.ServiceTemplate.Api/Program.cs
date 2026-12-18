using DailyMesh.ServiceTemplate.Api.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);
builder.AddApplicationLogging();

var app = builder.Build();

app.ConfigureApplication();

app.UseHttpsRedirection();
app.Run();

