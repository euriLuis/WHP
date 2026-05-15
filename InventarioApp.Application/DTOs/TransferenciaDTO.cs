namespace InventarioApp.Application.DTOs;

public class TransferenciaDTO
{
    public int Id { get; set; }
    public int AlmacenOrigen { get; set; }
    public int AlmacenDestino { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal MontoTotal { get; set; }
    public DateTime Fecha { get; set; }
    public DateTime? FechaRecepcion { get; set; }
    public int Estado { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public string AlmacenOrigenNombre { get; set; } = string.Empty;
    public string AlmacenDestinoNombre { get; set; } = string.Empty;
    public string ProductoNombre { get; set; } = string.Empty;
}
