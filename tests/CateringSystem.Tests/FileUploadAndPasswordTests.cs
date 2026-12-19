using CateringSystem.Models;
using CateringSystem.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CateringSystem.Tests;

public class FileUploadAndPasswordTests
{
    private sealed class FakeWebHostEnvironment : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "CateringUploadTests_" + Guid.NewGuid().ToString("N"));
        public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string ApplicationName { get; set; } = "CateringSystem";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
        public string ContentRootPath { get; set; } = Path.GetTempPath();
        public string EnvironmentName { get; set; } = "Development";
    }

    [Fact]
    public async Task HasValidMagicBytesAsync_AcceptsPngAndJpg_RejectsFakeBytes()
    {
        byte[] pngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];
        byte[] jpgHeader = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10];
        byte[] exeHeader = [0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00];

        Assert.True(await FileUploadService.HasValidMagicBytesAsync(new MemoryStream(pngHeader), ".png"));
        Assert.True(await FileUploadService.HasValidMagicBytesAsync(new MemoryStream(jpgHeader), ".jpg"));
        Assert.False(await FileUploadService.HasValidMagicBytesAsync(new MemoryStream(exeHeader), ".png"));
    }

    [Fact]
    public async Task SaveImageAsync_RejectsOversizedFileAndDisallowedExtension()
    {
        var env = new FakeWebHostEnvironment();
        var service = new FileUploadService(env);

        var badExtStream = new MemoryStream([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);
        var badExtFile = new FormFile(badExtStream, 0, badExtStream.Length, "ImageFile", "shell.php")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png"
        };

        var extResult = await service.SaveImageAsync(badExtFile, "menu");
        Assert.False(extResult.Succeeded);

        var bigStream = new MemoryStream(new byte[FileUploadService.MaxFileSizeBytes + 10]);
        var bigFile = new FormFile(bigStream, 0, bigStream.Length, "ImageFile", "photo.png")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/png"
        };

        var sizeResult = await service.SaveImageAsync(bigFile, "menu");
        Assert.False(sizeResult.Succeeded);
    }

    [Fact]
    public void PasswordHasher_RoundTrip_VerifiesCorrectAndRejectsWrongPassword()
    {
        var hasher = new PasswordHasher<Admin>();
        var admin = new Admin { Username = "admin", Email = "admin@example.com", FullName = "Admin" };
        var hash = hasher.HashPassword(admin, "StrongPass@2026");

        Assert.Equal(PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(admin, hash, "StrongPass@2026"));
        Assert.Equal(PasswordVerificationResult.Failed,
            hasher.VerifyHashedPassword(admin, hash, "WrongPassword"));
    }
}
