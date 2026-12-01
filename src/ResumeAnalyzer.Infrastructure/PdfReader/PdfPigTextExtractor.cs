using System.Text;
using ResumeAnalyzer.Core.Interfaces;
using UglyToad.PdfPig;

namespace ResumeAnalyzer.Infrastructure.PdfReader;

public class PdfPigTextExtractor : IPdfTextExtractor
{
    public Task<string> ExtractTextAsync(Stream pdfStream, CancellationToken cancellationToken = default)
    {
        // PdfPig synchronous hai, isliye alag thread pe chalate hain
        // taaki baaki requests ruk na jayein
        return Task.Run(() =>
        {
            var text = new StringBuilder();

            using var document = PdfDocument.Open(pdfStream);

            foreach (var page in document.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();
                text.AppendLine(page.Text);
            }

            return text.ToString().Trim();
        }, cancellationToken);
    }
}