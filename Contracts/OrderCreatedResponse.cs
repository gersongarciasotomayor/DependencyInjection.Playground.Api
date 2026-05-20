namespace DependencyInjection.Playground.Api.Contracts;

public class OrderCreatedResponse
{
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public string NotificationChannel { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
