using InventarioApp.Infrastructure.Data.Repositories;

namespace InventarioApp.Infrastructure.Data;

public interface IUnitOfWork : IDisposable
{
    IAlmacenRepository Almacenes { get; }
    ICategoriaRepository Categorias { get; }
    IProductoRepository Productos { get; }
    IMovimientoRepository Movimientos { get; }
    ITransferenciaRepository Transferencias { get; }
    IInventarioPorVariacionRepository InventariosPorVariacion { get; }
    ICierreCajaRepository CierresCaja { get; }
    Task<int> SaveChangesAsync();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly InventarioDbContext _context;

    public UnitOfWork(InventarioDbContext context)
    {
        _context = context;
        Almacenes = new AlmacenRepository(context);
        Categorias = new CategoriaRepository(context);
        Productos = new ProductoRepository(context);
        Movimientos = new MovimientoRepository(context);
        Transferencias = new TransferenciaRepository(context);
        InventariosPorVariacion = new InventarioPorVariacionRepository(context);
        CierresCaja = new CierreCajaRepository(context);
    }

    public IAlmacenRepository Almacenes { get; }
    public ICategoriaRepository Categorias { get; }
    public IProductoRepository Productos { get; }
    public IMovimientoRepository Movimientos { get; }
    public ITransferenciaRepository Transferencias { get; }
    public IInventarioPorVariacionRepository InventariosPorVariacion { get; }
    public ICierreCajaRepository CierresCaja { get; }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
