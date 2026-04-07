using System.ComponentModel.DataAnnotations;

namespace MicromercadoVentas.Models;

public class Venta
{
    [Key]
    public int IdVenta { get; set; }

    public DateTime Fecha { get; set; }

    [Range(0.01, 99999999.99)]
    public decimal Total { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}
