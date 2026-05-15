using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<Categoria?> GetByNombreAsync(int almacenId, string nombre);
    Task<List<Categoria>> GetByAlmacenAsync(int almacenId);
}

public class CategoriaRepository : BaseRepository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(InventarioDbContext context) : base(context)
    {
    }

    public Task<Categoria?> GetByNombreAsync(int almacenId, string nombre)
    {
        return DbSet.FirstOrDefaultAsync(c => c.AlmacenId == almacenId && c.Nombre == nombre);
    }

    public Task<List<Categoria>> GetByAlmacenAsync(int almacenId)
    {
        return DbSet.Where(c => c.AlmacenId == almacenId && c.EsActivo).OrderBy(c => c.Nombre).ToListAsync();
    }
}
