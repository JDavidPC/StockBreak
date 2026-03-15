using Microsoft.EntityFrameworkCore;
using StockBreak.Contracts;
using StockBreak.Data;

namespace StockBreak.Services;

public class InventoryService(StockDbContext dbContext) : IInventoryService
{
    public async Task<IReadOnlyList<InventoryItemResponse>> ObtenerInventarioAsync()
    {
        return await dbContext.Productos
            .AsNoTracking()
            .Include(x => x.Categoria)
            .Select(x => new InventoryItemResponse
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Precio = x.Precio,
                StockActual = x.StockActual,
                StockMinimo = x.StockMinimo,
                CategoriaId = x.CategoriaId,
                CategoriaNombre = x.Categoria != null ? x.Categoria.Nombre : string.Empty
            })
            .ToListAsync();
    }

    public async Task<IReadOnlyList<InventoryItemResponse>> ObtenerInventarioBajoAsync()
    {
        return await dbContext.Productos
            .AsNoTracking()
            .Include(x => x.Categoria)
            .Where(x => x.StockActual < x.StockMinimo)
            .Select(x => new InventoryItemResponse
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Precio = x.Precio,
                StockActual = x.StockActual,
                StockMinimo = x.StockMinimo,
                CategoriaId = x.CategoriaId,
                CategoriaNombre = x.Categoria != null ? x.Categoria.Nombre : string.Empty
            })
            .ToListAsync();
    }
}

