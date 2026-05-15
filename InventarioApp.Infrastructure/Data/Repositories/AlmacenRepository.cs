using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface IAlmacenRepository : IRepository<Almacen>
{
    Task<Almacen?> GetByNombreAsync(string nombre);
    Task<List<Almacen>> GetAllActiveAsync();
}

public class AlmacenRepository : BaseRepository<Almacen>, IAlmacenRepository
{
    public AlmacenRepository(InventarioDbContext context) : base(context)
    {
    }

    public Task<Almacen?> GetByNombreAsync(string nombre)
    {
        return DbSet.FirstOrDefaultAsync(a => a.Nombre == nombre);
    }

    public Task<List<Almacen>> GetAllActiveAsync()
    {
        return DbSet.Where(a => a.EsActivo).OrderBy(a => a.Nombre).ToListAsync();
    }
}
