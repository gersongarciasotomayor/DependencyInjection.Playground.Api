using DependencyInjection.Playground.Api.Contracts;

namespace DependencyInjection.Playground.Api.Services;

public class HttpNotificationService : INotificationService
{
    private readonly HttpClient _httpClient;

    public HttpNotificationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<NotificationResult> SendAsync(string message)
    {
        var request = new
        {
            channel = "Email",
            message
        };

        var response = await _httpClient.PostAsJsonAsync("/anything", request);
        response.EnsureSuccessStatusCode();

        return new NotificationResult
        {
            Channel = "Email",
            Message = message
        };
    }
}
