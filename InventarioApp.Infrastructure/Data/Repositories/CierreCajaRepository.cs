using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface ICierreCajaRepository : IRepository<CierreCaja>
{
    Task<CierreCaja?> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha);
    Task<List<CierreCaja>> GetByAlmacenAsync(int almacenId);
    Task<List<CierreCaja>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin);
}

public class CierreCajaRepository : BaseRepository<CierreCaja>, ICierreCajaRepository
{
    public CierreCajaRepository(InventarioDbContext context) : base(context)
    {
    }

    public override Task<CierreCaja?> GetByIdAsync(int id)
    {
        return IncludeAll().FirstOrDefaultAsync(cc => cc.Id == id);
    }

    public Task<CierreCaja?> GetByAlmacenAndFechaAsync(int almacenId, DateTime fecha)
    {
        var day = fecha.Date;
        return IncludeAll().FirstOrDefaultAsync(cc => cc.AlmacenId == almacenId && cc.FechaCierre == day);
    }

    public Task<List<CierreCaja>> GetByAlmacenAsync(int almacenId)
    {
        return IncludeAll().Where(cc => cc.AlmacenId == almacenId).OrderByDescending(cc => cc.FechaCierre).ToListAsync();
    }

    public Task<List<CierreCaja>> GetByAlmacenAndRangoFechaAsync(int almacenId, DateTime fechaInicio, DateTime fechaFin)
    {
        var start = fechaInicio.Date;
        var end = fechaFin.Date;
        return IncludeAll()
            .Where(cc => cc.AlmacenId == almacenId && cc.FechaCierre >= start && cc.FechaCierre <= end)
            .OrderByDescending(cc => cc.FechaCierre)
            .ToListAsync();
    }

    private IQueryable<CierreCaja> IncludeAll()
    {
        return DbSet.Include(cc => cc.Deudas).ThenInclude(d => d.Producto);
    }
}
