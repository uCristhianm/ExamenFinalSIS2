using System.ComponentModel.DataAnnotations;

namespace MicromercadoVentas.Models.ViewModels;

public class VentaCrearViewModel
{
    [Display(Name = "Detalles")]
    public List<VentaDetalleInputViewModel> Detalles { get; set; } = [new VentaDetalleInputViewModel()];

    public List<ProductoDisponibleViewModel> ProductosDisponibles { get; set; } = [];
}

public class VentaDetalleInputViewModel
{
    [Required(ErrorMessage = "Selecciona un producto.")]
    [Display(Name = "Producto")]
    public int? IdProducto { get; set; }

    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
    [Display(Name = "Cantidad")]
    public int? Cantidad { get; set; }
}

public class ProductoDisponibleViewModel
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class VentaListadoItemViewModel
{
    public int IdVenta { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public int TotalItems { get; set; }
    public List<VentaDetalleListadoViewModel> Detalles { get; set; } = [];
}

public class VentaDetalleListadoViewModel
{
    public string Producto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnitario;
}
