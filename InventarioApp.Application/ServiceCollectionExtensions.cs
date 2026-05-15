using InventarioApp.Application.Services;
using InventarioApp.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace InventarioApp.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInventarioApplication(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAlmacenService, AlmacenService>();
        services.AddScoped<ICategoriaService, CategoriaService>();
        services.AddScoped<IProductoService, ProductoService>();
        services.AddScoped<IMovimientoService, MovimientoService>();
        services.AddScoped<ITransferenciaService, TransferenciaService>();
        services.AddScoped<IInventarioPorVariacionService, InventarioPorVariacionService>();
        services.AddScoped<ICierreCajaService, CierreCajaService>();
        return services;
    }
}
