namespace InventarioApp.Application.DTOs;

public class CategoriaDTO
{
    public int Id { get; set; }
    public int AlmacenId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;
}
