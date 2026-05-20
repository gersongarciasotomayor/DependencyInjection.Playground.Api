using DependencyInjection.Playground.Api.Contracts;

namespace DependencyInjection.Playground.Api.Services;

public interface IOrderService
{
    Task<OrderCreatedResponse> CreateOrderAsync(string customerName, decimal amount);
}
