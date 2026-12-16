namespace ClinicFlow.Application.Common.Interfaces;

public interface INotificationService
{

    Task SendSmsAsync(string phoneNumber, CancellationToken cancellationToken = default);
}