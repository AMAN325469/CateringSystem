namespace CateringSystem.Services;

/// <summary>
/// Validates image uploads (extension, MIME type, 2 MB limit, magic bytes) and stores with random names.
/// </summary>
public class FileUploadService : IFileUploadService
{
    public const long MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    private static readonly HashSet<string> AllowedSubfolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "menu", "services"
    };

    private readonly IWebHostEnvironment _environment;

    public FileUploadService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<(bool Succeeded, string? RelativePath, string? ErrorMessage)> SaveImageAsync(
        IFormFile file,
        string subfolder,
        CancellationToken cancellationToken = default)
    {
        if (!AllowedSubfolders.Contains(subfolder))
        {
            return (false, null, "Invalid upload target folder.");
        }

        if (file.Length <= 0)
        {
            return (false, null, "Uploaded file is empty.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "Image size cannot exceed 2 MB.");
        }

        var extension = Path.GetExtension(file.FileName);
        if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
        {
            return (false, null, "Only .jpg, .jpeg, .png, and .webp image files are allowed.");
        }

        if (string.IsNullOrEmpty(file.ContentType) || !AllowedContentTypes.Contains(file.ContentType))
        {
            return (false, null, "Invalid image content type.");
        }

        await using var stream = file.OpenReadStream();
        if (!await HasValidMagicBytesAsync(stream, extension, cancellationToken))
        {
            return (false, null, "File contents do not match a valid JPG, PNG, or WEBP image.");
        }

        stream.Position = 0;

        var normalizedSubfolder = subfolder.ToLowerInvariant();
        var uploadsDir = Path.Combine(_environment.WebRootPath, "uploads", normalizedSubfolder);
        Directory.CreateDirectory(uploadsDir);

        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsDir, safeFileName);

        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await stream.CopyToAsync(output, cancellationToken);

        return (true, $"/uploads/{normalizedSubfolder}/{safeFileName}", null);
    }

    public void DeleteImageIfUploaded(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return;
        }

        if (!relativePath.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var trimmed = relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_environment.WebRootPath, trimmed));
        var uploadsRoot = Path.GetFullPath(Path.Combine(_environment.WebRootPath, "uploads"));

        if (fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    public static async Task<bool> HasValidMagicBytesAsync(
        Stream stream,
        string extension,
        CancellationToken cancellationToken = default)
    {
        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length), cancellationToken);
        if (bytesRead < 4)
        {
            return false;
        }

        var ext = extension.ToLowerInvariant();
        if (ext is ".jpg" or ".jpeg")
        {
            return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        }

        if (ext == ".png")
        {
            return bytesRead >= 8 &&
                   header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                   header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        }

        if (ext == ".webp")
        {
            return bytesRead >= 12 &&
                   header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' &&
                   header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';
        }

        return false;
    }
}
