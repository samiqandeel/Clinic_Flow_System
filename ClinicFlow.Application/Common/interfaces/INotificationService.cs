namespace ClinicFlow.Application.Common.Interfaces;

public interface INotificationService
{

    Task SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}