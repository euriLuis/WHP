namespace InventarioApp.Domain.Entities;

public class Producto : BaseEntity
{
    public int AlmacenId { get; set; }
    public int CategoriaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string? CodigoBarras { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public bool EsActivo { get; set; } = true;

    public Almacen Almacen { get; set; } = null!;
    public Categoria Categoria { get; set; } = null!;
    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    public ICollection<InventarioPorVariacion> Inventarios { get; set; } = new List<InventarioPorVariacion>();
    public ICollection<DeudaCierreCaja> DeudasCierreCaja { get; set; } = new List<DeudaCierreCaja>();
}
