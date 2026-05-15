namespace InventarioApp.Domain.Entities;

public class DeudaCierreCaja : BaseEntity
{
    public int CierreCajaId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal MontoTotal { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;

    public CierreCaja CierreCaja { get; set; } = null!;
    public Producto Producto { get; set; } = null!;
}
