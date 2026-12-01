using ResumeAnalyzer.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Resume Analyzer API is running 🚀");
app.MapResumeEndpoints();

app.Run();