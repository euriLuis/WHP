namespace InventarioApp.Domain.Entities;

public class InventarioPorVariacion : BaseEntity
{
    public int AlmacenId { get; set; }
    public int ProductoId { get; set; }
    public DateTime Fecha { get; set; }
    public int StockInicial { get; set; }
    public int Entradas { get; set; }
    public int Salidas { get; set; }
    public int Mermas { get; set; }
    public int? StockFinal { get; set; }
    public decimal Recaudacion { get; set; }

    public Almacen Almacen { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
