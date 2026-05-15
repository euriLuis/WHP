using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Tests.Services;

public class MovimientoServiceTests
{
    [Test]
    public async Task CreateAsync_EntradaAndSalida_UpdatesStock()
    {
        using var context = CreateContext();
        var unitOfWork = new UnitOfWork(context);
        var productoService = new ProductoService(unitOfWork);
        var movimientoService = new MovimientoService(unitOfWork, productoService);

        var producto = await productoService.CreateAsync(new ProductoDTO
        {
            AlmacenId = 1,
            CategoriaId = 1,
            Codigo = "P001",
            Nombre = "Producto prueba",
            PrecioCosto = 10,
            PrecioVenta = 15,
            Stock = 5,
            StockMinimo = 1
        });

        await movimientoService.CreateAsync(new MovimientoDTO
        {
            AlmacenId = 1,
            ProductoId = producto.Id,
            TipoMovimiento = (int)TipoMovimiento.Entrada,
            Cantidad = 10,
            Motivo = "Compra"
        });

        await movimientoService.CreateAsync(new MovimientoDTO
        {
            AlmacenId = 1,
            ProductoId = producto.Id,
            TipoMovimiento = (int)TipoMovimiento.Salida,
            Cantidad = 3,
            Motivo = "Venta"
        });

        var actual = await productoService.GetByIdAsync(producto.Id);
        Assert.That(actual!.Stock, Is.EqualTo(12));
    }

    private static InventarioDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<InventarioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new InventarioDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
