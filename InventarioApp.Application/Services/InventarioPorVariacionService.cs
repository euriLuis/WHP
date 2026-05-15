using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface IInventarioPorVariacionService
{
    Task<InventarioPorVariacionDTO> GetOrCreateAsync(int almacenId, int productoId, DateTime fecha);
    Task<InventarioPorVariacionDTO> UpdateAsync(int almacenId, int productoId, DateTime fecha, int? stockFinal);
    Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
    Task<InventarioPorVariacionDTO> CalculateAsync(int almacenId, int productoId, DateTime fecha);
}

public class InventarioPorVariacionService : IInventarioPorVariacionService
{
    private readonly IUnitOfWork _unitOfWork;

    public InventarioPorVariacionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<InventarioPorVariacionDTO> GetOrCreateAsync(int almacenId, int productoId, DateTime fecha)
    {
        var entity = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha)
            ?? await CalculateEntityAsync(almacenId, productoId, fecha);
        return Map(entity);
    }

    public async Task<InventarioPorVariacionDTO> UpdateAsync(int almacenId, int productoId, DateTime fecha, int? stockFinal)
    {
        var entity = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha)
            ?? await CalculateEntityAsync(almacenId, productoId, fecha);
        entity.StockFinal = stockFinal;
        _unitOfWork.InventariosPorVariacion.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        return (await _unitOfWork.InventariosPorVariacion.GetByAlmacenAndFechaAsync(almacenId, fecha)).Select(Map).ToList();
    }

    public async Task<List<InventarioPorVariacionDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        return (await _unitOfWork.InventariosPorVariacion.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin)).Select(Map).ToList();
    }

    public async Task<InventarioPorVariacionDTO> CalculateAsync(int almacenId, int productoId, DateTime fecha)
    {
        return Map(await CalculateEntityAsync(almacenId, productoId, fecha));
    }

    private async Task<InventarioPorVariacion> CalculateEntityAsync(int almacenId, int productoId, DateTime fecha)
    {
        var producto = await _unitOfWork.Productos.GetByIdAsync(productoId) ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");
        var movimientos = await _unitOfWork.Movimientos.GetByAlmacenAndFechaAsync(almacenId, fecha);
        var movimientosProducto = movimientos.Where(m => m.ProductoId == productoId).ToList();
        var entradas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Entrada).Sum(m => m.Cantidad);
        var salidas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Salida).Sum(m => m.Cantidad);
        var mermas = movimientosProducto.Where(m => m.TipoMovimiento == TipoMovimiento.Merma).Sum(m => m.Cantidad);
        var stockInicial = producto.Stock - entradas + salidas + mermas;

        var entity = await _unitOfWork.InventariosPorVariacion.GetByAlmacenProductoFechaAsync(almacenId, productoId, fecha);
        if (entity is null)
        {
            entity = new InventarioPorVariacion { AlmacenId = almacenId, ProductoId = productoId, Fecha = fecha.Date };
            await _unitOfWork.InventariosPorVariacion.AddAsync(entity);
        }

        entity.StockInicial = Math.Max(0, stockInicial);
        entity.Entradas = entradas;
        entity.Salidas = salidas;
        entity.Mermas = mermas;
        entity.Recaudacion = salidas * producto.PrecioVenta;
        entity.Producto = producto;
        await _unitOfWork.SaveChangesAsync();
        return entity;
    }

    private static InventarioPorVariacionDTO Map(InventarioPorVariacion entity) => new()
    {
        Id = entity.Id,
        AlmacenId = entity.AlmacenId,
        ProductoId = entity.ProductoId,
        Fecha = entity.Fecha,
        StockInicial = entity.StockInicial,
        Entradas = entity.Entradas,
        Salidas = entity.Salidas,
        Mermas = entity.Mermas,
        StockFinal = entity.StockFinal,
        Recaudacion = entity.Recaudacion,
        ProductoNombre = entity.Producto?.Nombre ?? string.Empty
    };
}
