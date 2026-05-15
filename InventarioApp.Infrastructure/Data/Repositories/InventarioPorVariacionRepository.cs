using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface IInventarioPorVariacionRepository : IRepository<InventarioPorVariacion>
{
    Task<InventarioPorVariacion?> GetByAlmacenProductoFechaAsync(int almacenId, int productoId, DateTime fecha);
    Task<List<InventarioPorVariacion>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<List<InventarioPorVariacion>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
}

public class InventarioPorVariacionRepository : BaseRepository<InventarioPorVariacion>, IInventarioPorVariacionRepository
{
    public InventarioPorVariacionRepository(InventarioDbContext context) : base(context)
    {
    }

    public Task<InventarioPorVariacion?> GetByAlmacenProductoFechaAsync(int almacenId, int productoId, DateTime fecha)
    {
        var day = fecha.Date;
        return DbSet.Include(ipv => ipv.Producto)
            .FirstOrDefaultAsync(ipv => ipv.AlmacenId == almacenId && ipv.ProductoId == productoId && ipv.Fecha == day);
    }

    public Task<List<InventarioPorVariacion>> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        var day = fecha.Date;
        return DbSet.Include(ipv => ipv.Producto)
            .Where(ipv => ipv.AlmacenId == almacenId && ipv.Fecha == day)
            .OrderBy(ipv => ipv.Producto.Nombre)
            .ToListAsync();
    }

    public Task<List<InventarioPorVariacion>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        var start = fechaInicio.Date;
        var end = fechaFin.Date;
        return DbSet.Include(ipv => ipv.Producto)
            .Where(ipv => ipv.AlmacenId == almacenId && ipv.Fecha >= start && ipv.Fecha <= end)
            .OrderByDescending(ipv => ipv.Fecha)
            .ToListAsync();
    }
}
