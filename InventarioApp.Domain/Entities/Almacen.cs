namespace InventarioApp.Domain.Entities;

public class Almacen : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Ubicacion { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;

    public ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    public ICollection<Movimiento> Movimientos { get; set; } = new List<Movimiento>();
    public ICollection<InventarioPorVariacion> Inventarios { get; set; } = new List<InventarioPorVariacion>();
    public ICollection<CierreCaja> CierresCaja { get; set; } = new List<CierreCaja>();
}
