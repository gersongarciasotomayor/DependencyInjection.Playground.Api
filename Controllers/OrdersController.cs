using DependencyInjection.Playground.Api.Requests.Orders;
using DependencyInjection.Playground.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjection.Playground.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var response = await _orderService.CreateOrderAsync(request.CustomerName, request.Amount);

        return Ok(response);
    }
}
