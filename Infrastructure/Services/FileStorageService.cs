using Application.Common.Interfaces.Services;

namespace Infrastructure.Services;

public class FileStorageService : IFileStorage
{
    public Task<string> UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
    {
        return Task.FromResult(path);
    }
}