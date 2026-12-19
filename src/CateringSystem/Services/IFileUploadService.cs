namespace CateringSystem.Services;

/// <summary>
/// Handles validated image uploads and cleanup under wwwroot/uploads.
/// </summary>
public interface IFileUploadService
{
    Task<(bool Succeeded, string? RelativePath, string? ErrorMessage)> SaveImageAsync(
        IFormFile file,
        string subfolder,
        CancellationToken cancellationToken = default);

    void DeleteImageIfUploaded(string? relativePath);
}
