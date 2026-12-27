using ClinicFlow.Application.Common.Interfaces;

using Microsoft.Extensions.Logging;

namespace ClinicFlow.Infrastructure.Services;

/// <summary>
/// ‏تنفيذ مؤقت بيكتب الرسالة في الـ Log بدل ما يبعت SMS حقيقي.
/// </summary>
public sealed class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    private readonly ILogger<NotificationService> _logger = logger;

    public Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _logger.LogInformation("SMS (not sent, logging only) to {Phone}: {Message}", Mask(phoneNumber), message);

        return Task.CompletedTask;
    }

    private static string Mask(string phone) =>
        phone.Length <= 3 ? "***" : $"***{phone[^3..]}";
}
