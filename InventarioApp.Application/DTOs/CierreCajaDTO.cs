namespace InventarioApp.Application.DTOs;

public class CierreCajaDTO
{
    public int Id { get; set; }
    public int AlmacenId { get; set; }
    public DateTime FechaCierre { get; set; }
    public decimal RecaudacionCalculada { get; set; }
    public decimal EfectivoRecogido { get; set; }
    public decimal Diferencia { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public int Estado { get; set; }
    public List<DeudaCierreCajaDTO> Deudas { get; set; } = new();
}

public class DeudaCierreCajaDTO
{
    public int Id { get; set; }
    public int CierreCajaId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal MontoTotal { get; set; }
    public string ClienteNombre { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string ProductoNombre { get; set; } = string.Empty;
}
