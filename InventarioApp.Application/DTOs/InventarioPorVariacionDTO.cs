namespace InventarioApp.Application.DTOs;

public class InventarioPorVariacionDTO
{
    public int Id { get; set; }
    public int AlmacenId { get; set; }
    public int ProductoId { get; set; }
    public DateTime Fecha { get; set; }
    public int StockInicial { get; set; }
    public int Entradas { get; set; }
    public int Salidas { get; set; }
    public int Mermas { get; set; }
    public int? StockFinal { get; set; }
    public decimal Recaudacion { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
}
