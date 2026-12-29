using ArchitecturePoc.Api.Configuration;
using ArchitecturePoc.Api.Endpoints;
using ArchitecturePoc.Application;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplication();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();
builder.AddObservability();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");
app.MapQuotationEndpoints();
app.Run();

public partial class Program;
