namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task<string> UploadAsync(Stream stream, string path, CancellationToken cancellationToken);
}