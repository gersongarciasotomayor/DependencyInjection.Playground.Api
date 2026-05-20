using DependencyInjection.Playground.Api.Contracts;

namespace DependencyInjection.Playground.Api.Services;

public interface INotificationService
{
    Task<NotificationResult> SendAsync(string message);
}
