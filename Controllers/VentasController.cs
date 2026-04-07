using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MicromercadoVentas.Data;
using MicromercadoVentas.Models;
using MicromercadoVentas.Models.ViewModels;

namespace MicromercadoVentas.Controllers;

public class VentasController(MicromercadoContext context) : Controller
{
    private readonly MicromercadoContext _context = context;

    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .AsNoTracking()
            .OrderByDescending(v => v.Fecha)
            .Select(v => new VentaListadoItemViewModel
            {
                IdVenta = v.IdVenta,
                Fecha = v.Fecha,
                Total = v.Total,
                TotalItems = v.Detalles.Sum(d => d.Cantidad),
                Detalles = v.Detalles
                    .Select(d => new VentaDetalleListadoViewModel
                    {
                        Producto = d.Producto != null ? d.Producto.Nombre : "Producto",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario
                    })
                    .ToList()
            })
            .ToListAsync();

        return View(ventas);
    }

    public async Task<IActionResult> Crear()
    {
        var vm = new VentaCrearViewModel
        {
            ProductosDisponibles = await ObtenerProductosDisponiblesAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(VentaCrearViewModel model)
    {
        model.Detalles = model.Detalles.Where(d => d.IdProducto.HasValue || d.Cantidad.HasValue).ToList();

        if (model.Detalles.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Debes ingresar al menos un detalle de venta.");
        }

        if (!ModelState.IsValid)
        {
            model.ProductosDisponibles = await ObtenerProductosDisponiblesAsync();
            return View(model);
        }

        var detallesAgrupados = model.Detalles
            .GroupBy(d => d.IdProducto!.Value)
            .Select(g => new
            {
                IdProducto = g.Key,
                Cantidad = g.Sum(x => x.Cantidad!.Value)
            })
            .ToList();

        var idsProductos = detallesAgrupados.Select(x => x.IdProducto).ToList();

        var productos = await _context.Productos
            .Where(p => idsProductos.Contains(p.IdProducto))
            .ToDictionaryAsync(p => p.IdProducto);

        var inventarios = await _context.Inventarios
            .Where(i => idsProductos.Contains(i.IdProducto))
            .ToDictionaryAsync(i => i.IdProducto);

        foreach (var detalle in detallesAgrupados)
        {
            if (!productos.ContainsKey(detalle.IdProducto))
            {
                ModelState.AddModelError(string.Empty, "Se detecto un producto no valido en el formulario.");
                continue;
            }

            if (!inventarios.TryGetValue(detalle.IdProducto, out var inventario))
            {
                ModelState.AddModelError(string.Empty, $"El producto '{productos[detalle.IdProducto].Nombre}' no tiene registro en inventario.");
                continue;
            }

            if (inventario.Stock < detalle.Cantidad)
            {
                ModelState.AddModelError(string.Empty, $"Stock insuficiente para '{productos[detalle.IdProducto].Nombre}'. Disponible: {inventario.Stock}.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.ProductosDisponibles = await ObtenerProductosDisponiblesAsync();
            return View(model);
        }

        var total = detallesAgrupados.Sum(d => d.Cantidad * productos[d.IdProducto].Precio);

        await using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            var venta = new Venta
            {
                Fecha = DateTime.Now,
                Total = total
            };

            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            foreach (var detalle in detallesAgrupados)
            {
                var producto = productos[detalle.IdProducto];
                var inventario = inventarios[detalle.IdProducto];

                _context.DetallesVenta.Add(new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = detalle.IdProducto,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = producto.Precio
                });

                inventario.Stock -= detalle.Cantidad;
            }

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            TempData["Ok"] = $"Venta registrada correctamente. Nro venta: {venta.IdVenta}.";
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            await tx.RollbackAsync();
            ModelState.AddModelError(string.Empty, "Ocurrio un error al registrar la venta.");
            model.ProductosDisponibles = await ObtenerProductosDisponiblesAsync();
            return View(model);
        }
    }

    private async Task<List<ProductoDisponibleViewModel>> ObtenerProductosDisponiblesAsync()
    {
        return await _context.Productos
            .AsNoTracking()
            .Join(_context.Inventarios.AsNoTracking(),
                p => p.IdProducto,
                i => i.IdProducto,
                (p, i) => new ProductoDisponibleViewModel
                {
                    IdProducto = p.IdProducto,
                    Nombre = p.Nombre,
                    Codigo = p.Codigo,
                    Precio = p.Precio,
                    Stock = i.Stock
                })
            .Where(p => p.Stock > 0)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }
}
