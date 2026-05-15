namespace InventarioApp.Application.DTOs;

public class AlmacenDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
}
