using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data;

public class InventarioDbContext : DbContext
{
    public InventarioDbContext(DbContextOptions<InventarioDbContext> options) : base(options)
    {
    }

    public DbSet<Almacen> Almacenes => Set<Almacen>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Movimiento> Movimientos => Set<Movimiento>();
    public DbSet<Transferencia> Transferencias => Set<Transferencia>();
    public DbSet<InventarioPorVariacion> InventariosPorVariacion => Set<InventarioPorVariacion>();
    public DbSet<CierreCaja> CierresCaja => Set<CierreCaja>();
    public DbSet<DeudaCierreCaja> DeudasCierreCaja => Set<DeudaCierreCaja>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Almacen>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.Nombre).IsUnique();
            entity.Property(a => a.Nombre).HasMaxLength(120).IsRequired();
            entity.HasData(
                new Almacen { Id = 1, Nombre = "Almacen Principal", Descripcion = "Stock general", Ubicacion = "Local", FechaCreacion = new DateTime(2026, 1, 1) },
                new Almacen { Id = 2, Nombre = "Mostrador", Descripcion = "Punto de venta", Ubicacion = "Frente", FechaCreacion = new DateTime(2026, 1, 1) });
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => new { c.AlmacenId, c.Nombre }).IsUnique();
            entity.Property(c => c.Nombre).HasMaxLength(120).IsRequired();
            entity.HasOne(c => c.Almacen).WithMany(a => a.Categorias).HasForeignKey(c => c.AlmacenId);
            entity.HasData(
                new Categoria { Id = 1, AlmacenId = 1, Nombre = "General", Descripcion = "Categoria inicial", FechaCreacion = new DateTime(2026, 1, 1) },
                new Categoria { Id = 2, AlmacenId = 2, Nombre = "General", Descripcion = "Categoria inicial", FechaCreacion = new DateTime(2026, 1, 1) });
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.HasIndex(p => new { p.AlmacenId, p.Codigo }).IsUnique();
            entity.Property(p => p.Codigo).HasMaxLength(80).IsRequired();
            entity.Property(p => p.Nombre).HasMaxLength(180).IsRequired();
            entity.Property(p => p.PrecioCosto).HasPrecision(18, 2);
            entity.Property(p => p.PrecioVenta).HasPrecision(18, 2);
            entity.HasOne(p => p.Almacen).WithMany(a => a.Productos).HasForeignKey(p => p.AlmacenId);
            entity.HasOne(p => p.Categoria).WithMany(c => c.Productos).HasForeignKey(p => p.CategoriaId);
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => m.Fecha);
            entity.HasIndex(m => m.TipoMovimiento);
            entity.HasIndex(m => new { m.AlmacenId, m.Fecha });
            entity.HasOne(m => m.Almacen).WithMany(a => a.Movimientos).HasForeignKey(m => m.AlmacenId);
            entity.HasOne(m => m.Producto).WithMany(p => p.Movimientos).HasForeignKey(m => m.ProductoId);
        });

        modelBuilder.Entity<Transferencia>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.PrecioUnitario).HasPrecision(18, 2);
            entity.Property(t => t.MontoTotal).HasPrecision(18, 2);
            entity.HasOne(t => t.AlmacenOrigenNav).WithMany().HasForeignKey(t => t.AlmacenOrigen).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.AlmacenDestinoNav).WithMany().HasForeignKey(t => t.AlmacenDestino).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(t => t.Producto).WithMany().HasForeignKey(t => t.ProductoId);
        });

        modelBuilder.Entity<InventarioPorVariacion>(entity =>
        {
            entity.HasKey(ipv => ipv.Id);
            entity.HasIndex(ipv => new { ipv.AlmacenId, ipv.ProductoId, ipv.Fecha }).IsUnique();
            entity.HasIndex(ipv => ipv.Fecha);
            entity.HasIndex(ipv => new { ipv.AlmacenId, ipv.Fecha });
            entity.Property(ipv => ipv.Recaudacion).HasPrecision(18, 2);
            entity.HasOne(ipv => ipv.Almacen).WithMany(a => a.Inventarios).HasForeignKey(ipv => ipv.AlmacenId);
            entity.HasOne(ipv => ipv.Producto).WithMany(p => p.Inventarios).HasForeignKey(ipv => ipv.ProductoId);
        });

        modelBuilder.Entity<CierreCaja>(entity =>
        {
            entity.HasKey(cc => cc.Id);
            entity.HasIndex(cc => new { cc.AlmacenId, cc.FechaCierre }).IsUnique();
            entity.Property(cc => cc.RecaudacionCalculada).HasPrecision(18, 2);
            entity.Property(cc => cc.EfectivoRecogido).HasPrecision(18, 2);
            entity.Property(cc => cc.Diferencia).HasPrecision(18, 2);
            entity.HasOne(cc => cc.Almacen).WithMany(a => a.CierresCaja).HasForeignKey(cc => cc.AlmacenId);
        });

        modelBuilder.Entity<DeudaCierreCaja>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.MontoTotal).HasPrecision(18, 2);
            entity.HasOne(d => d.CierreCaja).WithMany(cc => cc.Deudas).HasForeignKey(d => d.CierreCajaId);
            entity.HasOne(d => d.Producto).WithMany(p => p.DeudasCierreCaja).HasForeignKey(d => d.ProductoId);
        });
    }
}
