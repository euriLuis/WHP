using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Tests.Integration;

public class DatabaseIntegrationTests
{
    [Test]
    public async Task DbContext_PersistsProductoWithCategoria()
    {
        var options = new DbContextOptionsBuilder<InventarioDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new InventarioDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var producto = new Producto
        {
            AlmacenId = 1,
            CategoriaId = 1,
            Codigo = "DB001",
            Nombre = "Persistencia",
            PrecioCosto = 2,
            PrecioVenta = 3,
            Stock = 4
        };

        context.Productos.Add(producto);
        await context.SaveChangesAsync();

        var persisted = await context.Productos.Include(p => p.Categoria).FirstAsync(p => p.Codigo == "DB001");
        Assert.That(persisted.Nombre, Is.EqualTo("Persistencia"));
        Assert.That(persisted.Categoria.Nombre, Is.EqualTo("General"));
    }
}
