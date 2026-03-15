using Microsoft.EntityFrameworkCore;
using StockBreak.Models;

namespace StockBreak.Data;

public class StockDbContext(DbContextOptions<StockDbContext> options) : DbContext(options)
{
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<OrdenReposicion> OrdenesReposicion => Set<OrdenReposicion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categorias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Precio).HasColumnType("decimal(18,2)");

            entity.HasOne(x => x.Categoria)
                .WithMany(x => x.Productos)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrdenReposicion>(entity =>
        {
            entity.ToTable("OrdenesReposicion");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(x => x.Producto)
                .WithMany(x => x.OrdenesReposicion)
                .HasForeignKey(x => x.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

