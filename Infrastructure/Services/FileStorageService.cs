using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services;

public class FileStorageService(IConfiguration configuration) : IFileStorage
{
    private readonly string _basePath = configuration["AppSettings:StoragePath"] ?? "uploads";

    public async Task<string> UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, path);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
        await stream.CopyToAsync(fileStream, cancellationToken);

        return path;
    }
}