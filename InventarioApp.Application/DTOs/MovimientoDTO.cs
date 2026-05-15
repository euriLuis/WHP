namespace InventarioApp.Application.DTOs;

public class MovimientoDTO
{
    public int Id { get; set; }
    public int AlmacenId { get; set; }
    public int ProductoId { get; set; }
    public int TipoMovimiento { get; set; }
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Usuario { get; set; } = "Sistema";
    public string ProductoNombre { get; set; } = string.Empty;
    public string TipoMovimientoNombre { get; set; } = string.Empty;
}
