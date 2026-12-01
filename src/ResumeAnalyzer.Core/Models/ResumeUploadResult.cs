namespace ResumeAnalyzer.Core.Models;

// Upload ke baad hum ye "receipt" wapas dete hain
public record ResumeUploadResult(
    string FileName,
    long SizeInBytes,
    string Message
);  