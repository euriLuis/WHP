namespace InventarioApp.Application.DTOs;

public class ProductoDTO
{
    public int Id { get; set; }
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
    public string CategoriaNombre { get; set; } = string.Empty;
}
