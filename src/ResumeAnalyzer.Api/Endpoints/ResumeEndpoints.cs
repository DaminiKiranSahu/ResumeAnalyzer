using ResumeAnalyzer.Core.Models;

namespace ResumeAnalyzer.Api.Endpoints;

public static class ResumeEndpoints
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public static void MapResumeEndpoints(this IEndpointRouteBuilder app)
    {
        // Saare resume wale darwaze "/api/resumes" se shuru honge
        var group = app.MapGroup("/api/resumes");

        group.MapPost("/upload", UploadResumeAsync)
             .DisableAntiforgery(); // API hai, browser form nahi
    }

    private static async Task<IResult> UploadResumeAsync(IFormFile file)
    {
        // 1. File khali to nahi?
        if (file is null || file.Length == 0)
            return Results.BadRequest("Please upload a file.");

        // 2. Size check
        if (file.Length > MaxFileSize)
            return Results.BadRequest("File is too large. Max 5 MB.");

        // 3. Extension check
        if (Path.GetExtension(file.FileName).ToLowerInvariant() != ".pdf")
            return Results.BadRequest("Only PDF files are allowed.");

        // 4. Andar se bhi check: har PDF "%PDF" se shuru hoti hai
        await using var stream = file.OpenReadStream();
        var header = new byte[4];
        await stream.ReadExactlyAsync(header, 0, 4);

        if (System.Text.Encoding.ASCII.GetString(header) != "%PDF")
            return Results.BadRequest("This is not a real PDF file.");

        var result = new ResumeUploadResult(
            file.FileName,
            file.Length,
            "Resume received successfully!");

        return Results.Ok(result);
    }
}