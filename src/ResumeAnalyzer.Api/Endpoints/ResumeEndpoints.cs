using ResumeAnalyzer.Core.Interfaces;
using ResumeAnalyzer.Core.Models;

namespace ResumeAnalyzer.Api.Endpoints;

public static class ResumeEndpoints
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public static void MapResumeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/resumes");

        group.MapPost("/upload", UploadResumeAsync)
             .DisableAntiforgery();
    }

    private static async Task<IResult> UploadResumeAsync(
        IFormFile file,
        IPdfTextExtractor pdfExtractor,
        CancellationToken cancellationToken)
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

        // 4. Andar se check: har PDF "%PDF" se shuru hoti hai
        await using var headerStream = file.OpenReadStream();
        var header = new byte[4];
        await headerStream.ReadExactlyAsync(header, 0, 4, cancellationToken);

        if (System.Text.Encoding.ASCII.GetString(header) != "%PDF")
            return Results.BadRequest("This is not a real PDF file.");

        // 5. Text nikalo (naya stream kholte hain, pehla 4 bytes padh chuka hai)
        string text;
        try
        {
            await using var pdfStream = file.OpenReadStream();
            text = await pdfExtractor.ExtractTextAsync(pdfStream, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Results.BadRequest("Could not read this PDF. It may be corrupted or protected.");
        }

        // 6. Scanned PDF (image wali) me text nahi hota
        if (string.IsNullOrWhiteSpace(text))
            return Results.BadRequest(
                "No text found. This looks like a scanned/image PDF. Please upload a text-based PDF.");

        var preview = text.Length > 300 ? text[..300] + "..." : text;

        var result = new ResumeUploadResult(
            file.FileName,
            file.Length,
            text.Length,
            preview);

        return Results.Ok(result);
    }
}