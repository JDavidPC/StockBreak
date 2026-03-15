using Microsoft.EntityFrameworkCore;
using StockBreak.Contracts;
using StockBreak.Data;
using StockBreak.Models;

namespace StockBreak.Services;

public class OrderService(StockDbContext dbContext) : IOrderService
{
    public async Task<CreateOrderResult> CrearOrdenAsync(CreateOrderRequest request)
    {
        if (request.Cantidad <= 0)
        {
            return new CreateOrderResult { Status = CreateOrderStatus.InvalidQuantity };
        }

        var productoExiste = await dbContext.Productos
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.ProductoId);

        if (!productoExiste)
        {
            return new CreateOrderResult { Status = CreateOrderStatus.ProductNotFound };
        }

        var orden = new OrdenReposicion
        {
            ProductoId = request.ProductoId,
            FechaSolicitud = DateTime.UtcNow,
            Cantidad = request.Cantidad,
            Estado = EstadoOrden.Pendiente
        };

        dbContext.OrdenesReposicion.Add(orden);
        await dbContext.SaveChangesAsync();

        return new CreateOrderResult
        {
            Status = CreateOrderStatus.Success,
            Order = new OrderResponse
            {
                Id = orden.Id,
                ProductoId = orden.ProductoId,
                FechaSolicitud = orden.FechaSolicitud,
                Cantidad = orden.Cantidad,
                Estado = orden.Estado.ToString()
            }
        };
    }
}

