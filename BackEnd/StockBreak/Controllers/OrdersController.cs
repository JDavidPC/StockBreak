using Microsoft.AspNetCore.Mvc;
using StockBreak.Contracts;
using StockBreak.Services;

namespace StockBreak.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Post([FromBody] CreateOrderRequest request)
    {
        var result = await orderService.CrearOrdenAsync(request);

        return result.Status switch
        {
            CreateOrderStatus.InvalidQuantity => BadRequest("La cantidad debe ser mayor a cero."),
            CreateOrderStatus.ProductNotFound => NotFound("El producto indicado no existe."),
            CreateOrderStatus.Success => Created($"/api/orders/{result.Order!.Id}", result.Order),
            _ => BadRequest()
        };
    }
}

