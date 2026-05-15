using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface IMovimientoService
{
    Task<MovimientoDTO> CreateAsync(MovimientoDTO dto);
    Task<List<MovimientoDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<List<MovimientoDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
    Task<List<MovimientoDTO>> GetByTipoAsync(int almacenId, TipoMovimiento tipo);
    Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha);
    Task<List<MovimientoDTO>> GetByProductoAsync(int productoId);
}

public class MovimientoService : IMovimientoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductoService _productoService;

    public MovimientoService(IUnitOfWork unitOfWork, IProductoService productoService)
    {
        _unitOfWork = unitOfWork;
        _productoService = productoService;
    }

    public async Task<MovimientoDTO> CreateAsync(MovimientoDTO dto)
    {
        if (dto.Cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        var producto = await _unitOfWork.Productos.GetByIdAsync(dto.ProductoId) ?? throw new KeyNotFoundException($"Producto {dto.ProductoId} no encontrado.");
        var tipo = (TipoMovimiento)dto.TipoMovimiento;
        if ((tipo == TipoMovimiento.Salida || tipo == TipoMovimiento.Merma) && producto.Stock < dto.Cantidad)
            throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {producto.Stock}");

        var entity = new Movimiento
        {
            AlmacenId = dto.AlmacenId,
            ProductoId = dto.ProductoId,
            TipoMovimiento = tipo,
            Cantidad = dto.Cantidad,
            Motivo = dto.Motivo.Trim(),
            Fecha = dto.Fecha == default ? DateTime.Now : dto.Fecha,
            Usuario = string.IsNullOrWhiteSpace(dto.Usuario) ? "Sistema" : dto.Usuario.Trim()
        };

        await _unitOfWork.Movimientos.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        if (tipo == TipoMovimiento.Entrada)
            await _productoService.AumentarStockAsync(dto.ProductoId, dto.Cantidad);
        else
            await _productoService.DisminuirStockAsync(dto.ProductoId, dto.Cantidad);

        entity.Producto = producto;
        return Map(entity);
    }

    public async Task<List<MovimientoDTO>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        return (await _unitOfWork.Movimientos.GetByAlmacenAndFechaAsync(almacenId, fecha)).Select(Map).ToList();
    }

    public async Task<List<MovimientoDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        return (await _unitOfWork.Movimientos.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin)).Select(Map).ToList();
    }

    public async Task<List<MovimientoDTO>> GetByTipoAsync(int almacenId, TipoMovimiento tipo)
    {
        return (await _unitOfWork.Movimientos.GetByAlmacenAndTipoAsync(almacenId, tipo)).Select(Map).ToList();
    }

    public Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha)
    {
        return _unitOfWork.Movimientos.GetRecaudacionDiariaAsync(almacenId, fecha);
    }

    public async Task<List<MovimientoDTO>> GetByProductoAsync(int productoId)
    {
        return (await _unitOfWork.Movimientos.GetByProductoAsync(productoId)).Select(Map).ToList();
    }

    private static MovimientoDTO Map(Movimiento entity) => new()
    {
        Id = entity.Id,
        AlmacenId = entity.AlmacenId,
        ProductoId = entity.ProductoId,
        TipoMovimiento = (int)entity.TipoMovimiento,
        Cantidad = entity.Cantidad,
        Motivo = entity.Motivo,
        Fecha = entity.Fecha,
        Usuario = entity.Usuario,
        ProductoNombre = entity.Producto?.Nombre ?? string.Empty,
        TipoMovimientoNombre = entity.TipoMovimiento.ToString()
    };
}
