using System.ComponentModel.DataAnnotations;

namespace MicromercadoVentas.Models;

public class Producto
{
    [Key]
    public int IdProducto { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Codigo { get; set; } = string.Empty;

    [Range(0.01, 99999999.99)]
    public decimal Precio { get; set; }

    public Inventario? Inventario { get; set; }

    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}
