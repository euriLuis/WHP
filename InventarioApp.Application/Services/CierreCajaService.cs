using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface ICierreCajaService
{
    Task<CierreCajaDTO> CreateAsync(int almacenId, DateTime fecha);
    Task<CierreCajaDTO?> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<CierreCajaDTO> CloseCajaAsync(int id, decimal efectivoRecogido, string observaciones);
    Task<CierreCajaDTO> AddDeudaAsync(int cierreCajaId, int productoId, int cantidad, string clienteNombre);
    Task<List<CierreCajaDTO>> GetByAlmacenAsync(int almacenId);
    Task<List<CierreCajaDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
}

public class CierreCajaService : ICierreCajaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CierreCajaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CierreCajaDTO> CreateAsync(int almacenId, DateTime fecha)
    {
        if (await _unitOfWork.CierresCaja.GetByAlmacenAndFechaAsync(almacenId, fecha) is not null)
            throw new InvalidOperationException("Ya existe un cierre para esa fecha.");

        var recaudacion = await _unitOfWork.Movimientos.GetRecaudacionDiariaAsync(almacenId, fecha);
        var entity = new CierreCaja
        {
            AlmacenId = almacenId,
            FechaCierre = fecha.Date,
            RecaudacionCalculada = recaudacion,
            Estado = EstadoCierreCaja.Abierto
        };

        await _unitOfWork.CierresCaja.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<CierreCajaDTO?> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        var entity = await _unitOfWork.CierresCaja.GetByAlmacenAndFechaAsync(almacenId, fecha);
        return entity is null ? null : Map(entity);
    }

    public async Task<CierreCajaDTO> CloseCajaAsync(int id, decimal efectivoRecogido, string observaciones)
    {
        var entity = await _unitOfWork.CierresCaja.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Cierre {id} no encontrado.");
        if (entity.Estado != EstadoCierreCaja.Abierto)
            throw new InvalidOperationException("Solo se pueden cerrar cajas abiertas.");

        entity.EfectivoRecogido = efectivoRecogido;
        entity.Diferencia = entity.RecaudacionCalculada - efectivoRecogido;
        entity.Observaciones = observaciones.Trim();
        entity.Estado = EstadoCierreCaja.Cerrado;
        _unitOfWork.CierresCaja.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<CierreCajaDTO> AddDeudaAsync(int cierreCajaId, int productoId, int cantidad, string clienteNombre)
    {
        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        var cierre = await _unitOfWork.CierresCaja.GetByIdAsync(cierreCajaId) ?? throw new KeyNotFoundException($"Cierre {cierreCajaId} no encontrado.");
        if (cierre.Estado != EstadoCierreCaja.Abierto)
            throw new InvalidOperationException("Solo se pueden agregar deudas a cajas abiertas.");
        var producto = await _unitOfWork.Productos.GetByIdAsync(productoId) ?? throw new KeyNotFoundException($"Producto {productoId} no encontrado.");

        cierre.Deudas.Add(new DeudaCierreCaja
        {
            CierreCajaId = cierreCajaId,
            ProductoId = productoId,
            Cantidad = cantidad,
            MontoTotal = cantidad * producto.PrecioVenta,
            ClienteNombre = clienteNombre.Trim(),
            Producto = producto
        });
        _unitOfWork.CierresCaja.Update(cierre);
        await _unitOfWork.SaveChangesAsync();
        return Map(cierre);
    }

    public async Task<List<CierreCajaDTO>> GetByAlmacenAsync(int almacenId)
    {
        return (await _unitOfWork.CierresCaja.GetByAlmacenAsync(almacenId)).Select(Map).ToList();
    }

    public async Task<List<CierreCajaDTO>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        return (await _unitOfWork.CierresCaja.GetByAlmacenAndRangoFechaAsync(almacenId, fechaInicio, fechaFin)).Select(Map).ToList();
    }

    private static CierreCajaDTO Map(CierreCaja entity) => new()
    {
        Id = entity.Id,
        AlmacenId = entity.AlmacenId,
        FechaCierre = entity.FechaCierre,
        RecaudacionCalculada = entity.RecaudacionCalculada,
        EfectivoRecogido = entity.EfectivoRecogido,
        Diferencia = entity.Diferencia,
        Observaciones = entity.Observaciones,
        Estado = (int)entity.Estado,
        Deudas = entity.Deudas.Select(d => new DeudaCierreCajaDTO
        {
            Id = d.Id,
            CierreCajaId = d.CierreCajaId,
            ProductoId = d.ProductoId,
            Cantidad = d.Cantidad,
            MontoTotal = d.MontoTotal,
            ClienteNombre = d.ClienteNombre,
            Observaciones = d.Observaciones,
            ProductoNombre = d.Producto?.Nombre ?? string.Empty
        }).ToList()
    };
}
