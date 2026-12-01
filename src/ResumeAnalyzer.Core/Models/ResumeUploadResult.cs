namespace ResumeAnalyzer.Core.Models;

public record ResumeUploadResult(
    string FileName,
    long SizeInBytes,
    int ExtractedCharacterCount,
    string TextPreview
);