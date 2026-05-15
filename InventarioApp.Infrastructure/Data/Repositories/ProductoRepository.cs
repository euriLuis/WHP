using InventarioApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Infrastructure.Data.Repositories;

public interface IProductoRepository : IRepository<Producto>
{
    Task<Producto?> GetByCodigoAsync(int almacenId, string codigo);
    Task<List<Producto>> GetByAlmacenAsync(int almacenId);
    Task<List<Producto>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId);
    Task<List<Producto>> SearchAsync(int almacenId, string searchTerm);
    Task<List<Producto>> GetLowStockAsync(int almacenId);
}

public class ProductoRepository : BaseRepository<Producto>, IProductoRepository
{
    public ProductoRepository(InventarioDbContext context) : base(context)
    {
    }

    public override Task<Producto?> GetByIdAsync(int id)
    {
        return DbSet.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<Producto?> GetByCodigoAsync(int almacenId, string codigo)
    {
        return DbSet.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.AlmacenId == almacenId && p.Codigo == codigo);
    }

    public Task<List<Producto>> GetByAlmacenAsync(int almacenId)
    {
        return DbSet.Include(p => p.Categoria)
            .Where(p => p.AlmacenId == almacenId && p.EsActivo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public Task<List<Producto>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId)
    {
        return DbSet.Include(p => p.Categoria)
            .Where(p => p.AlmacenId == almacenId && p.CategoriaId == categoriaId && p.EsActivo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public Task<List<Producto>> SearchAsync(int almacenId, string searchTerm)
    {
        return DbSet.Include(p => p.Categoria)
            .Where(p => p.AlmacenId == almacenId && p.EsActivo &&
                (p.Nombre.Contains(searchTerm) || p.Codigo.Contains(searchTerm) || (p.CodigoBarras != null && p.CodigoBarras.Contains(searchTerm))))
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public Task<List<Producto>> GetLowStockAsync(int almacenId)
    {
        return DbSet.Include(p => p.Categoria)
            .Where(p => p.AlmacenId == almacenId && p.EsActivo && p.Stock <= p.StockMinimo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }
}
