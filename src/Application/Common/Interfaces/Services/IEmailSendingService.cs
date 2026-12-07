namespace Application.Common.Interfaces.Services;

public interface IEmailSendingService
{
    Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken);
}