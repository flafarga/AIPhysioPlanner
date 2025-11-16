namespace AIPhysioPlanner.Backend.Services;

public interface IBlobStorageService
{
    Task<string> UploadPdfAsync(string planId, byte[] pdfBytes);
    Task<string> GetPdfUrlAsync(string planId);
    Task<bool> DeletePdfAsync(string planId);
}
