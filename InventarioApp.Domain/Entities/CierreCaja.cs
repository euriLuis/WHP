using InventarioApp.Domain.Enums;

namespace InventarioApp.Domain.Entities;

public class CierreCaja : BaseEntity
{
    public int AlmacenId { get; set; }
    public DateTime FechaCierre { get; set; }
    public decimal RecaudacionCalculada { get; set; }
    public decimal EfectivoRecogido { get; set; }
    public decimal Diferencia { get; set; }
    public string Observaciones { get; set; } = string.Empty;
    public EstadoCierreCaja Estado { get; set; } = EstadoCierreCaja.Abierto;

    public Almacen Almacen { get; set; } = null!;
    public ICollection<DeudaCierreCaja> Deudas { get; set; } = new List<DeudaCierreCaja>();
}
