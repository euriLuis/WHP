using InventarioApp.Application.DTOs;
using InventarioApp.Application.Services;
using InventarioApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Tests.Services;

public class AlmacenServiceTests
{
    [Test]
    public async Task CreateAsync_WithValidName_PersistsAlmacen()
    {
        using var context = CreateContext();
        var service = new AlmacenService(new UnitOfWork(context));

        var result = await service.CreateAsync(new AlmacenDTO
        {
            Nombre = "Deposito",
            Descripcion = "Almacen secundario",
            Ubicacion = "Patio"
        });

        Assert.That(result.Id, Is.GreaterThan(0));
        Assert.That((await service.GetAllActiveAsync()).Any(a => a.Nombre == "Deposito"), Is.True);
    }

    [Test]
    public async Task CreateAsync_WithDuplicateName_Throws()
    {
        using var context = CreateContext();
        var service = new AlmacenService(new UnitOfWork(context));
        await service.CreateAsync(new AlmacenDTO { Nombre = "Bodega" });

        Assert.ThrowsAsync<InvalidOperationException>(async () => await service.CreateAsync(new AlmacenDTO { Nombre = "Bodega" }));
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
