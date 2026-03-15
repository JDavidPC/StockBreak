using StockBreak.Contracts;

namespace StockBreak.Services;

public enum CreateOrderStatus
{
    Success,
    InvalidQuantity,
    ProductNotFound
}

public class CreateOrderResult
{
    public CreateOrderStatus Status { get; set; }
    public OrderResponse? Order { get; set; }
}

