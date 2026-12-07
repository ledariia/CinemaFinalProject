using Application.Common.Interfaces.Services;

namespace Api.Tests.Integration.Common;

public class FakeEmailSendingService : IEmailSendingService
{
    public List<(string To, string Subject, string Body)> SentEmails { get; } = [];

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        SentEmails.Add((to, subject, body));
        return Task.CompletedTask;
    }
}

public class FakeFileStorageService : IFileStorage
{
    public List<string> UploadedPaths { get; } = [];

    public Task<string> UploadAsync(Stream stream, string path, CancellationToken cancellationToken)
    {
        UploadedPaths.Add(path);
        return Task.FromResult(path);
    }
}