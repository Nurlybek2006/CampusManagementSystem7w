using CampusManagementSystem.Services.Interfaces;
using SkiaSharp;

namespace CampusManagementSystem.Services;

public sealed class ProfileImageService(
    IWebHostEnvironment environment,
    ILogger<ProfileImageService> logger) : IProfileImageService
{
    public const long MaxFileSize = 2 * 1024 * 1024;
    private const int MaxDimension = 8000;
    private const long MaxPixels = 40_000_000;
    private static readonly HashSet<string> AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private static readonly HashSet<string> AllowedMimeTypes = ["image/jpeg", "image/png"];
    private readonly string _uploadRoot = Path.GetFullPath(Path.Combine(environment.WebRootPath, "uploads", "students"));

    public async Task<ProfileImageResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
            return ProfileImageResult.Failure("Жүктелген файл жарамды сурет емес.");
        if (file.Length > MaxFileSize)
            return ProfileImageResult.Failure("Файлдың өлшемі 2 МБ-тан аспауы керек.");

        var extension = Path.GetExtension(Path.GetFileName(file.FileName)).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension) || !AllowedMimeTypes.Contains(file.ContentType))
            return ProfileImageResult.Failure("Тек JPEG және PNG форматтарына рұқсат етіледі.");

        try
        {
            await using var input = file.OpenReadStream();
            using var data = SKData.Create(input);
            using var codec = SKCodec.Create(data);
            if (codec is null)
                return ProfileImageResult.Failure("Жүктелген файл жарамды сурет емес.");

            var expectedFormat = extension == ".png" ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg;
            if (codec.EncodedFormat != expectedFormat ||
                (expectedFormat == SKEncodedImageFormat.Png && file.ContentType != "image/png") ||
                (expectedFormat == SKEncodedImageFormat.Jpeg && file.ContentType != "image/jpeg"))
                return ProfileImageResult.Failure("Тек JPEG және PNG форматтарына рұқсат етіледі.");

            var info = codec.Info;
            if (info.Width <= 0 || info.Height <= 0 || info.Width > MaxDimension || info.Height > MaxDimension ||
                (long)info.Width * info.Height > MaxPixels)
                return ProfileImageResult.Failure("Жүктелген файл жарамды сурет емес.");

            using var bitmap = SKBitmap.Decode(codec);
            if (bitmap is null)
                return ProfileImageResult.Failure("Жүктелген файл жарамды сурет емес.");

            Directory.CreateDirectory(_uploadRoot);
            var safeExtension = expectedFormat == SKEncodedImageFormat.Png ? ".png" : ".jpg";
            var fileName = $"{Guid.NewGuid():N}{safeExtension}";
            var fullPath = GetSafePath(fileName);
            using var image = SKImage.FromBitmap(bitmap);
            using var encoded = image.Encode(expectedFormat, 90);
            await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
            encoded.SaveTo(output);
            await output.FlushAsync(cancellationToken);
            return ProfileImageResult.Success($"/uploads/students/{fileName}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            logger.LogError(exception, "Студент профилінің суретін сақтау сәтсіз аяқталды.");
            return ProfileImageResult.Failure("Суретті сақтау кезінде қате пайда болды.");
        }
    }

    public Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return Task.CompletedTask;
        try
        {
            var fileName = Path.GetFileName(relativePath);
            var fullPath = GetSafePath(fileName);
            if (File.Exists(fullPath)) File.Delete(fullPath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            logger.LogWarning(exception, "Профиль суретін жою мүмкін болмады: {Path}", relativePath);
        }
        return Task.CompletedTask;
    }

    private string GetSafePath(string fileName)
    {
        var candidate = Path.GetFullPath(Path.Combine(_uploadRoot, Path.GetFileName(fileName)));
        if (!candidate.StartsWith(_uploadRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Қауіпсіз емес файл жолы.");
        return candidate;
    }
}
