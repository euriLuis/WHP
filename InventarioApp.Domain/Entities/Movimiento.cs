using InventarioApp.Domain.Enums;

namespace InventarioApp.Domain.Entities;

public class Movimiento : BaseEntity
{
    public int AlmacenId { get; set; }
    public int ProductoId { get; set; }
    public TipoMovimiento TipoMovimiento { get; set; }
    public int Cantidad { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Usuario { get; set; } = "Sistema";

    public Almacen Almacen { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
