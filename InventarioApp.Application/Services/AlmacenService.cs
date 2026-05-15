using InventarioApp.Application.DTOs;
using InventarioApp.Domain.Entities;
using InventarioApp.Infrastructure.Data;

namespace InventarioApp.Application.Services;

public interface IAlmacenService
{
    Task<AlmacenDTO> CreateAsync(AlmacenDTO dto);
    Task<AlmacenDTO?> GetByIdAsync(int id);
    Task<List<AlmacenDTO>> GetAllAsync();
    Task<List<AlmacenDTO>> GetAllActiveAsync();
    Task<AlmacenDTO> UpdateAsync(int id, AlmacenDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsByNameAsync(string nombre);
}

public class AlmacenService : IAlmacenService
{
    private readonly IUnitOfWork _unitOfWork;

    public AlmacenService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AlmacenDTO> CreateAsync(AlmacenDTO dto)
    {
        ValidateName(dto.Nombre);
        if (await ExistsByNameAsync(dto.Nombre))
            throw new InvalidOperationException($"Ya existe un almacen con el nombre '{dto.Nombre}'.");

        var entity = new Almacen { Nombre = dto.Nombre.Trim(), Descripcion = dto.Descripcion.Trim(), Ubicacion = dto.Ubicacion.Trim() };
        await _unitOfWork.Almacenes.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<AlmacenDTO?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.Almacenes.GetByIdAsync(id);
        return entity is null ? null : Map(entity);
    }

    public async Task<List<AlmacenDTO>> GetAllAsync()
    {
        return (await _unitOfWork.Almacenes.GetAllAsync()).Select(Map).ToList();
    }

    public async Task<List<AlmacenDTO>> GetAllActiveAsync()
    {
        return (await _unitOfWork.Almacenes.GetAllActiveAsync()).Select(Map).ToList();
    }

    public async Task<AlmacenDTO> UpdateAsync(int id, AlmacenDTO dto)
    {
        ValidateName(dto.Nombre);
        var entity = await _unitOfWork.Almacenes.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Almacen {id} no encontrado.");
        var existing = await _unitOfWork.Almacenes.GetByNombreAsync(dto.Nombre.Trim());
        if (existing is not null && existing.Id != id)
            throw new InvalidOperationException($"El nombre '{dto.Nombre}' ya esta en uso.");

        entity.Nombre = dto.Nombre.Trim();
        entity.Descripcion = dto.Descripcion.Trim();
        entity.Ubicacion = dto.Ubicacion.Trim();
        _unitOfWork.Almacenes.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return Map(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.Almacenes.GetByIdAsync(id);
        if (entity is null)
            return false;

        entity.EsActivo = false;
        _unitOfWork.Almacenes.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsByNameAsync(string nombre)
    {
        return await _unitOfWork.Almacenes.GetByNombreAsync(nombre.Trim()) is not null;
    }

    private static void ValidateName(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del almacen es obligatorio.", nameof(nombre));
    }

    private static AlmacenDTO Map(Almacen entity) => new()
    {
        Id = entity.Id,
        Nombre = entity.Nombre,
        Descripcion = entity.Descripcion,
        Ubicacion = entity.Ubicacion,
        EsActivo = entity.EsActivo,
        FechaCreacion = entity.FechaCreacion
    };
}
