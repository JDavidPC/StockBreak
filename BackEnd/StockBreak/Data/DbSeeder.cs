using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using StockBreak.Models;

namespace StockBreak.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IWebHostEnvironment environment)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<StockDbContext>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.Productos.AnyAsync())
        {
            return;
        }

        var seedFilePath = Path.Combine(environment.ContentRootPath, "SeedData", "productos.json");
        if (!File.Exists(seedFilePath))
        {
            return;
        }

        var json = await File.ReadAllTextAsync(seedFilePath);
        var productosSeed = JsonSerializer.Deserialize<List<ProductoSeedItem>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (productosSeed is null || productosSeed.Count == 0)
        {
            return;
        }

        var categorias = productosSeed
            .GroupBy(x => x.CategoriaNombre, StringComparer.OrdinalIgnoreCase)
            .Select(x => new Categoria { Nombre = x.First().CategoriaNombre })
            .ToList();

        dbContext.Categorias.AddRange(categorias);
        await dbContext.SaveChangesAsync();

        var categoriaPorNombre = await dbContext.Categorias
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Nombre, x => x.Id, StringComparer.OrdinalIgnoreCase);

        var productos = productosSeed
            .Where(x => categoriaPorNombre.ContainsKey(x.CategoriaNombre))
            .Select(x => new Producto
            {
                Nombre = x.Nombre,
                Precio = x.Precio,
                StockActual = x.StockActual,
                StockMinimo = x.StockMinimo,
                CategoriaId = categoriaPorNombre[x.CategoriaNombre]
            })
            .ToList();

        dbContext.Productos.AddRange(productos);
        await dbContext.SaveChangesAsync();
    }

    private sealed class ProductoSeedItem
    {
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }
}

