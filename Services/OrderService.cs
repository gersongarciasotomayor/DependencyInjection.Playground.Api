using DependencyInjection.Playground.Api.Contracts;

namespace DependencyInjection.Playground.Api.Services;

public class OrderService : IOrderService
{
    private readonly INotificationService _notificationService;

    public OrderService(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<OrderCreatedResponse> CreateOrderAsync(string customerName, decimal amount)
    {
        var normalizedCustomerName = customerName.Trim();
        var normalizedAmount = decimal.Round(amount, 2);
        var createdAtUtc = DateTime.UtcNow;
        var orderNumber = $"ORD-{createdAtUtc:yyyyMMddHHmmss}";

        var notification = await _notificationService.SendAsync(
            $"Hola {normalizedCustomerName}, tu pedido {orderNumber} por S/ {normalizedAmount} fue registrado correctamente.");

        return new OrderCreatedResponse
        {
            OrderNumber = orderNumber,
            CustomerName = normalizedCustomerName,
            Amount = normalizedAmount,
            CreatedAtUtc = createdAtUtc,
            NotificationChannel = notification.Channel,
            Message = notification.Message
        };
    }
}
