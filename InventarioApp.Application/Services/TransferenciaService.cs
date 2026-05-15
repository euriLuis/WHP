using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface ITransferenciaService
{
    Task<TransferenciaDTO> CreateAsync(TransferenciaDTO dto);
    Task<TransferenciaDTO> ReceiveAsync(int id);
    Task<TransferenciaDTO> RejectAsync(int id);
    Task<List<TransferenciaDTO>> GetPendientesAsync();
    Task<List<TransferenciaDTO>> GetByAlmacenOrigenAsync(int almacenOrigen);
    Task<List<TransferenciaDTO>> GetByAlmacenDestinoAsync(int almacenDestino);
    Task<List<TransferenciaDTO>> GetByFechaAsync(DateTime fecha);
    Task<TransferenciaDTO?> GetByIdAsync(int id);
}

public class TransferenciaService : ITransferenciaService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMovimientoService _movimientoService;

    public TransferenciaService(IUnitOfWork unitOfWork, IMovimientoService movimientoService)
    {
        _unitOfWork = unitOfWork;
        _movimientoService = movimientoService;
    }

    public async Task<TransferenciaDTO> CreateAsync(TransferenciaDTO dto)
    {
        if (dto.AlmacenOrigen == dto.AlmacenDestino)
            throw new InvalidOperationException("El almacen origen y destino deben ser diferentes.");
        if (dto.Cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");
        if (await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenOrigen) is null || await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenDestino) is null)
            throw new KeyNotFoundException("Almacen origen o destino invalido.");
        var producto = await _unitOfWork.Productos.GetByIdAsync(dto.ProductoId) ?? throw new KeyNotFoundException("Producto no encontrado.");
        if (producto.Stock < dto.Cantidad)
            throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {producto.Stock}");

        var entity = new Transferencia
        {
            AlmacenOrigen = dto.AlmacenOrigen,
            AlmacenDestino = dto.AlmacenDestino,
            ProductoId = dto.ProductoId,
            Cantidad = dto.Cantidad,
            PrecioUnitario = dto.PrecioUnitario > 0 ? dto.PrecioUnitario : producto.PrecioCosto,
            MontoTotal = dto.Cantidad * (dto.PrecioUnitario > 0 ? dto.PrecioUnitario : producto.PrecioCosto),
            Fecha = DateTime.Now,
            Estado = EstadoTransferencia.Pendiente,
            Observaciones = dto.Observaciones.Trim()
        };

        await _unitOfWork.Transferencias.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }

    public async Task<TransferenciaDTO> ReceiveAsync(int id)
    {
        var entity = await _unitOfWork.Transferencias.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Transferencia {id} no encontrada.");
        if (entity.Estado != EstadoTransferencia.Pendiente)
            throw new InvalidOperationException("Solo se pueden recibir transferencias pendientes.");

        await _movimientoService.CreateAsync(new MovimientoDTO
        {
            AlmacenId = entity.AlmacenOrigen,
            ProductoId = entity.ProductoId,
            TipoMovimiento = (int)TipoMovimiento.Salida,
            Cantidad = entity.Cantidad,
            Motivo = $"Transferencia hacia almacen {entity.AlmacenDestino}"
        });

        entity.Estado = EstadoTransferencia.Recibida;
        entity.FechaRecepcion = DateTime.Now;
        _unitOfWork.Transferencias.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }

    public async Task<TransferenciaDTO> RejectAsync(int id)
    {
        var entity = await _unitOfWork.Transferencias.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Transferencia {id} no encontrada.");
        if (entity.Estado != EstadoTransferencia.Pendiente)
            throw new InvalidOperationException("Solo se pueden rechazar transferencias pendientes.");

        entity.Estado = EstadoTransferencia.Rechazada;
        _unitOfWork.Transferencias.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }

    public async Task<List<TransferenciaDTO>> GetPendientesAsync()
    {
        return await MapListAsync(await _unitOfWork.Transferencias.GetPendientesAsync());
    }

    public async Task<List<TransferenciaDTO>> GetByAlmacenOrigenAsync(int almacenOrigen)
    {
        return await MapListAsync(await _unitOfWork.Transferencias.GetByAlmacenOrigenAsync(almacenOrigen));
    }

    public async Task<List<TransferenciaDTO>> GetByAlmacenDestinoAsync(int almacenDestino)
    {
        return await MapListAsync(await _unitOfWork.Transferencias.GetByAlmacenDestinoAsync(almacenDestino));
    }

    public async Task<List<TransferenciaDTO>> GetByFechaAsync(DateTime fecha)
    {
        return await MapListAsync(await _unitOfWork.Transferencias.GetByFechaAsync(fecha));
    }

    public async Task<TransferenciaDTO?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.Transferencias.GetByIdAsync(id);
        return entity is null ? null : await MapAsync(entity);
    }

    private async Task<List<TransferenciaDTO>> MapListAsync(IEnumerable<Transferencia> entities)
    {
        var result = new List<TransferenciaDTO>();
        foreach (var entity in entities)
            result.Add(await MapAsync(entity));
        return result;
    }

    private async Task<TransferenciaDTO> MapAsync(Transferencia entity)
    {
        var origen = entity.AlmacenOrigenNav ?? await _unitOfWork.Almacenes.GetByIdAsync(entity.AlmacenOrigen);
        var destino = entity.AlmacenDestinoNav ?? await _unitOfWork.Almacenes.GetByIdAsync(entity.AlmacenDestino);
        var producto = entity.Producto ?? await _unitOfWork.Productos.GetByIdAsync(entity.ProductoId);
        return new TransferenciaDTO
        {
            Id = entity.Id,
            AlmacenOrigen = entity.AlmacenOrigen,
            AlmacenDestino = entity.AlmacenDestino,
            ProductoId = entity.ProductoId,
            Cantidad = entity.Cantidad,
            PrecioUnitario = entity.PrecioUnitario,
            MontoTotal = entity.MontoTotal,
            Fecha = entity.Fecha,
            FechaRecepcion = entity.FechaRecepcion,
            Estado = (int)entity.Estado,
            Observaciones = entity.Observaciones,
            AlmacenOrigenNombre = origen?.Nombre ?? string.Empty,
            AlmacenDestinoNombre = destino?.Nombre ?? string.Empty,
            ProductoNombre = producto?.Nombre ?? string.Empty
        };
    }
}
