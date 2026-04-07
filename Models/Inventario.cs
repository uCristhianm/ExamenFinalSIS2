using System.ComponentModel.DataAnnotations;

namespace MicromercadoVentas.Models;

public class Inventario
{
    [Key]
    public int IdInventario { get; set; }

    public int IdProducto { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public Producto? Producto { get; set; }
}
