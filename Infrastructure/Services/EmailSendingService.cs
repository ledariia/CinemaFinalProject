using Application.Common.Interfaces.Services;

namespace Infrastructure.Services;

public class EmailSendingService : IEmailSendingService
{
    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}