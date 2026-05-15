namespace InventarioApp.Domain.Entities;

public class Categoria : BaseEntity
{
    public int AlmacenId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public bool EsActivo { get; set; } = true;

    public Almacen Almacen { get; set; } = null!;
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
