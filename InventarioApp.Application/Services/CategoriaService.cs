using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface ICategoriaService
{
    Task<CategoriaDTO> CreateAsync(CategoriaDTO dto);
    Task<List<CategoriaDTO>> GetByAlmacenAsync(int almacenId);
    Task<CategoriaDTO> UpdateAsync(int id, CategoriaDTO dto);
    Task<bool> DeleteAsync(int id);
}

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaDTO> CreateAsync(CategoriaDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre de la categoria es obligatorio.");
        if (await _unitOfWork.Almacenes.GetByIdAsync(dto.AlmacenId) is null)
            throw new KeyNotFoundException("El almacen no existe.");
        if (await _unitOfWork.Categorias.GetByNombreAsync(dto.AlmacenId, dto.Nombre.Trim()) is not null)
            throw new InvalidOperationException("Ya existe una categoria con ese nombre en el almacen.");

        var entity = new Categoria { AlmacenId = dto.AlmacenId, Nombre = dto.Nombre.Trim(), Descripcion = dto.Descripcion.Trim() };
        await _unitOfWork.Categorias.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<List<CategoriaDTO>> GetByAlmacenAsync(int almacenId)
    {
        return (await _unitOfWork.Categorias.GetByAlmacenAsync(almacenId)).Select(Map).ToList();
    }

    public async Task<CategoriaDTO> UpdateAsync(int id, CategoriaDTO dto)
    {
        var entity = await _unitOfWork.Categorias.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Categoria {id} no encontrada.");
        entity.Nombre = dto.Nombre.Trim();
        entity.Descripcion = dto.Descripcion.Trim();
        _unitOfWork.Categorias.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (entity is null)
            return false;

        entity.EsActivo = false;
        _unitOfWork.Categorias.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static CategoriaDTO Map(Categoria entity) => new()
    {
        Id = entity.Id,
        AlmacenId = entity.AlmacenId,
        Nombre = entity.Nombre,
        Descripcion = entity.Descripcion,
        EsActivo = entity.EsActivo
    };
}
