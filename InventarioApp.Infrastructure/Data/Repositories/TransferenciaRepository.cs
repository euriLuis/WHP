using InventarioApp.Domain.Entities;
using InventarioApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface ITransferenciaRepository : IRepository<Transferencia>
{
    Task<List<Transferencia>> GetPendientesAsync();
    Task<List<Transferencia>> GetByAlmacenOrigenAsync(int almacenOrigen);
    Task<List<Transferencia>> GetByAlmacenDestinoAsync(int almacenDestino);
    Task<List<Transferencia>> GetByFechaAsync(DateTime fecha);
}

public class TransferenciaRepository : BaseRepository<Transferencia>, ITransferenciaRepository
{
    public TransferenciaRepository(InventarioDbContext context) : base(context)
    {
    }

    public override Task<Transferencia?> GetByIdAsync(int id)
    {
        return IncludeAll().FirstOrDefaultAsync(t => t.Id == id);
    }

    public Task<List<Transferencia>> GetPendientesAsync()
    {
        return IncludeAll().Where(t => t.Estado == EstadoTransferencia.Pendiente).OrderBy(t => t.Fecha).ToListAsync();
    }

    public Task<List<Transferencia>> GetByAlmacenOrigenAsync(int almacenOrigen)
    {
        return IncludeAll().Where(t => t.AlmacenOrigen == almacenOrigen).OrderByDescending(t => t.Fecha).ToListAsync();
    }

    public Task<List<Transferencia>> GetByAlmacenDestinoAsync(int almacenDestino)
    {
        return IncludeAll().Where(t => t.AlmacenDestino == almacenDestino).OrderByDescending(t => t.Fecha).ToListAsync();
    }

    public Task<List<Transferencia>> GetByFechaAsync(DateTime fecha)
    {
        var start = fecha.Date;
        var end = start.AddDays(1);
        return IncludeAll().Where(t => t.Fecha >= start && t.Fecha < end).OrderByDescending(t => t.Fecha).ToListAsync();
    }

    private IQueryable<Transferencia> IncludeAll()
    {
        return DbSet.Include(t => t.AlmacenOrigenNav).Include(t => t.AlmacenDestinoNav).Include(t => t.Producto);
    }
}
