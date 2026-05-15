using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface IProductoService
{
    Task<ProductoDTO> CreateAsync(ProductoDTO dto);
    Task<ProductoDTO?> GetByIdAsync(int id);
    Task<ProductoDTO?> GetByCodigoAsync(int almacenId, string codigo);
    Task<List<ProductoDTO>> GetByAlmacenAsync(int almacenId);
    Task<List<ProductoDTO>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId);
    Task<List<ProductoDTO>> SearchAsync(int almacenId, string searchTerm);
    Task<List<ProductoDTO>> GetLowStockAsync(int almacenId);
    Task<ProductoDTO> UpdateAsync(int id, ProductoDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> AumentarStockAsync(int productoId, int cantidad);
    Task<bool> DisminuirStockAsync(int productoId, int cantidad);
}

public class ProductoService : IProductoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductoDTO> CreateAsync(ProductoDTO dto)
    {
        ValidateProducto(dto);
        if (await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenId) is null)
            throw new KeyNotFoundException("El almacen no existe.");
        if (await _unitOfWork.Categorias.GetByIdAsync(dto.CategoriaId) is null)
            throw new KeyNotFoundException("La categoria no existe.");
        if (await _unitOfWork.Productos.GetByCodigoAsync(dto.AlmacenId, dto.Codigo.Trim()) is not null)
            throw new InvalidOperationException($"Ya existe un producto con el codigo '{dto.Codigo}' en este almacen.");

        var entity = new Producto
        {
            AlmacenId = dto.AlmacenId,
            CategoriaId = dto.CategoriaId,
            Codigo = dto.Codigo.Trim(),
            CodigoBarras = string.IsNullOrWhiteSpace(dto.CodigoBarras) ? null : dto.CodigoBarras.Trim(),
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            PrecioCosto = dto.PrecioCosto,
            PrecioVenta = dto.PrecioVenta,
            Stock = dto.Stock,
            StockMinimo = dto.StockMinimo
        };

        await _unitOfWork.Productos.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<ProductoDTO?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.Productos.GetByIdAsync(id);
        return entity is null ? null : Map(entity);
    }

    public async Task<ProductoDTO?> GetByCodigoAsync(int almacenId, string codigo)
    {
        var entity = await _unitOfWork.Productos.GetByCodigoAsync(almacenId, codigo);
        return entity is null ? null : Map(entity);
    }

    public async Task<List<ProductoDTO>> GetByAlmacenAsync(int almacenId)
    {
        return (await _unitOfWork.Productos.GetByAlmacenAsync(almacenId)).Select(Map).ToList();
    }

    public async Task<List<ProductoDTO>> GetByAlmacenAndCategoriaAsync(int almacenId, int categoriaId)
    {
        return (await _unitOfWork.Productos.GetByAlmacenAndCategoriaAsync(almacenId, categoriaId)).Select(Map).ToList();
    }

    public async Task<List<ProductoDTO>> SearchAsync(int almacenId, string searchTerm)
    {
        return (await _unitOfWork.Productos.SearchAsync(almacenId, searchTerm.Trim())).Select(Map).ToList();
    }

    public async Task<List<ProductoDTO>> GetLowStockAsync(int almacenId)
    {
        return (await _unitOfWork.Productos.GetLowStockAsync(almacenId)).Select(Map).ToList();
    }

    public async Task<ProductoDTO> UpdateAsync(int id, ProductoDTO dto)
    {
        ValidateProducto(dto);
        var entity = await _unitOfWork.Productos.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Producto {id} no encontrado.");
        entity.CategoriaId = dto.CategoriaId;
        entity.CodigoBarras = string.IsNullOrWhiteSpace(dto.CodigoBarras) ? null : dto.CodigoBarras.Trim();
        entity.Nombre = dto.Nombre.Trim();
        entity.Descripcion = dto.Descripcion.Trim();
        entity.PrecioCosto = dto.PrecioCosto;
        entity.PrecioVenta = dto.PrecioVenta;
        entity.StockMinimo = dto.StockMinimo;
        _unitOfWork.Productos.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.Productos.GetByIdAsync(id);
        if (entity is null)
            return false;

        entity.EsActivo = false;
        _unitOfWork.Productos.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public Task<bool> AumentarStockAsync(int productoId, int cantidad) => CambiarStockAsync(productoId, cantidad);

    public Task<bool> DisminuirStockAsync(int productoId, int cantidad) => CambiarStockAsync(productoId, -cantidad);

    private async Task<bool> CambiarStockAsync(int productoId, int delta)
    {
        if (delta == 0)
            return true;
        var entity = await _unitOfWork.Productos.GetByIdAsync(productoId);
        if (entity is null)
            return false;
        if (entity.Stock + delta < 0)
            throw new InvalidOperationException($"Stock insuficiente. Stock disponible: {entity.Stock}");

        entity.Stock += delta;
        _unitOfWork.Productos.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static void ValidateProducto(ProductoDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo))
            throw new ArgumentException("El codigo es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");
        if (dto.PrecioCosto < 0 || dto.PrecioVenta < 0)
            throw new ArgumentException("Los precios no pueden ser negativos.");
        if (dto.Stock < 0 || dto.StockMinimo < 0)
            throw new ArgumentException("El stock no puede ser negativo.");
    }

    private static ProductoDTO Map(Producto entity) => new()
    {
        Id = entity.Id,
        AlmacenId = entity.AlmacenId,
        CategoriaId = entity.CategoriaId,
        Codigo = entity.Codigo,
        CodigoBarras = entity.CodigoBarras,
        Nombre = entity.Nombre,
        Descripcion = entity.Descripcion,
        PrecioCosto = entity.PrecioCosto,
        PrecioVenta = entity.PrecioVenta,
        Stock = entity.Stock,
        StockMinimo = entity.StockMinimo,
        EsActivo = entity.EsActivo,
        CategoriaNombre = entity.Categoria?.Nombre ?? string.Empty
    };
}
