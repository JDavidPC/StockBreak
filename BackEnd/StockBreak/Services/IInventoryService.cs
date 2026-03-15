using StockBreak.Contracts;

namespace StockBreak.Services;

public interface IInventoryService
{
    Task<IReadOnlyList<InventoryItemResponse>> ObtenerInventarioAsync();
    Task<IReadOnlyList<InventoryItemResponse>> ObtenerInventarioBajoAsync();
}

