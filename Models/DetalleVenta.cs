using System.ComponentModel.DataAnnotations;

namespace MicromercadoVentas.Models;

public class DetalleVenta
{
    [Key]
    public int IdDetalle { get; set; }

    public int IdVenta { get; set; }

    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    [Range(0.01, 99999999.99)]
    public decimal PrecioUnitario { get; set; }

    public Venta? Venta { get; set; }

    public Producto? Producto { get; set; }
}
