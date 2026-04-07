using Microsoft.EntityFrameworkCore;
using MicromercadoVentas.Models;

namespace MicromercadoVentas.Data;

public class MicromercadoContext(DbContextOptions<MicromercadoContext> options) : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("producto");
            entity.HasKey(e => e.IdProducto);
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Nombre).HasColumnName("nombre");
            entity.Property(e => e.Codigo).HasColumnName("codigo");
            entity.Property(e => e.Precio).HasColumnName("precio").HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.ToTable("inventario");
            entity.HasKey(e => e.IdInventario);
            entity.Property(e => e.IdInventario).HasColumnName("id_inventario");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasIndex(e => e.IdProducto).IsUnique();

            entity.HasOne(e => e.Producto)
                .WithOne(p => p.Inventario)
                .HasForeignKey<Inventario>(e => e.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.ToTable("venta");
            entity.HasKey(e => e.IdVenta);
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Total).HasColumnName("total").HasColumnType("decimal(10,2)");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.ToTable("detalle_venta");
            entity.HasKey(e => e.IdDetalle);
            entity.Property(e => e.IdDetalle).HasColumnName("id_detalle");
            entity.Property(e => e.IdVenta).HasColumnName("id_venta");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario").HasColumnType("decimal(10,2)");

            entity.HasOne(e => e.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(e => e.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Producto)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(e => e.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
