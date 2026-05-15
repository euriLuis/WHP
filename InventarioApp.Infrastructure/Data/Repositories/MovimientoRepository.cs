using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface IMovimientoRepository : IRepository<Movimiento>
{
    Task<List<Movimiento>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<List<Movimiento>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
    Task<List<Movimiento>> GetByAlmacenAndTipoAsync(int almacenId, TipoMovimiento tipo);
    Task<List<Movimiento>> GetByProductoAsync(int productoId);
    Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha);
}

public class MovimientoRepository : BaseRepository<Movimiento>, IMovimientoRepository
{
    public MovimientoRepository(InventarioDbContext context) : base(context)
    {
    }

    public Task<List<Movimiento>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        var start = fecha.Date;
        var end = start.AddDays(1);
        return DbSet.Include(m => m.Producto)
            .Where(m => m.AlmacenId == almacenId && m.Fecha >= start && m.Fecha < end)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }

    public Task<List<Movimiento>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        var start = fechaInicio.Date;
        var end = fechaFin.Date.AddDays(1);
        return DbSet.Include(m => m.Producto)
            .Where(m => m.AlmacenId == almacenId && m.Fecha >= start && m.Fecha < end)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }

    public Task<List<Movimiento>> GetByAlmacenAndTipoAsync(int almacenId, TipoMovimiento tipo)
    {
        return DbSet.Include(m => m.Producto)
            .Where(m => m.AlmacenId == almacenId && m.TipoMovimiento == tipo)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }

    public Task<List<Movimiento>> GetByProductoAsync(int productoId)
    {
        return DbSet.Include(m => m.Producto)
            .Where(m => m.ProductoId == productoId)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }

    public async Task<decimal> GetRecaudacionDiariaAsync(int almacenId, DateTime fecha)
    {
        var movimientos = await GetByAlmacenAndFechaAsync(almacenId, fecha);
        return movimientos
            .Where(m => m.TipoMovimiento == TipoMovimiento.Salida)
            .Sum(m => m.Cantidad * m.Producto.PrecioVenta);
    }
}
