using Microsoft.AspNetCore.Http;

namespace CampusManagementSystem.Services.Interfaces;

public interface IProfileImageService
{
    Task<ProfileImageResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
    Task DeleteAsync(string? relativePath, CancellationToken cancellationToken = default);
}

public sealed record ProfileImageResult(bool Succeeded, string? RelativePath = null, string? Error = null)
{
    public static ProfileImageResult Success(string path) => new(true, path);
    public static ProfileImageResult Failure(string error) => new(false, Error: error);
}
