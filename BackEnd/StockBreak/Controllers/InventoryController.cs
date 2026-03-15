using Microsoft.AspNetCore.Mvc;
using StockBreak.Contracts;
using StockBreak.Services;

namespace StockBreak.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InventoryItemResponse>>> Get()
    {
        var productos = await inventoryService.ObtenerInventarioAsync();
        return Ok(productos);
    }

    [HttpGet("low-stock")]
    public async Task<ActionResult<IEnumerable<InventoryItemResponse>>> GetLowStock()
    {
        var productos = await inventoryService.ObtenerInventarioBajoAsync();
        return Ok(productos);
    }
}

