using InventarioApp.Domain.Enums;

namespace InventarioApp.Domain.Entities;

public class Transferencia : BaseEntity
{
    public int AlmacenOrigen { get; set; }
    public int AlmacenDestino { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal MontoTotal { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public DateTime? FechaRecepcion { get; set; }
    public EstadoTransferencia Estado { get; set; } = EstadoTransferencia.Pendiente;
    public string Observaciones { get; set; } = string.Empty;

    public Almacen AlmacenOrigenNav { get; set; } = null!;
    public Almacen AlmacenDestinoNav { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
