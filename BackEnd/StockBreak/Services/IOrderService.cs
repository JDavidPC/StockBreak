using StockBreak.Contracts;

namespace StockBreak.Services;

public interface IOrderService
{
    Task<CreateOrderResult> CrearOrdenAsync(CreateOrderRequest request);
}

