using ResumeAnalyzer.Api.Endpoints;
using ResumeAnalyzer.Core.Interfaces;
using ResumeAnalyzer.Infrastructure.PdfReader;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<IPdfTextExtractor, PdfPigTextExtractor>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "Resume Analyzer API is running 🚀");
app.MapResumeEndpoints();

app.Run();