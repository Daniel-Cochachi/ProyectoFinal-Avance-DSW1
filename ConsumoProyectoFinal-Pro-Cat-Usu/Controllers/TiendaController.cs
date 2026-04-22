using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class TiendaController : Controller
    {
        private readonly ProductoService _productoService;
        private readonly CategoriaService _categoriaService;
        private readonly VentaService _ventaService;

        public TiendaController(ProductoService productoService, CategoriaService categoriaService, VentaService ventaService)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
            _ventaService = ventaService;
        }

        public async Task<IActionResult> Index(int? categoriaId)
        {
            // Obtener productos desde la API
            var productos = await _productoService.GetProductosAsync(""); // Token vacío si es público
            var categorias = await _categoriaService.GetCategoriasAsync("");

            if (categoriaId.HasValue)
            {
                productos = productos.Where(p => p.CategoriaId == categoriaId).ToList();
            }

            ViewBag.Categorias = categorias;
            ViewBag.CategoriaSeleccionada = categoriaId;

            return View(productos);
        }

        public async Task<IActionResult> Carrito()
        {
            var carrito = GetCarrito();
            return View(carrito);
        }

        [HttpPost]
        public IActionResult AgregarAlCarrito(int productoId, string nombre, decimal precio, int cantidad = 1)
        {
            var carrito = GetCarrito();
            var item = carrito.FirstOrDefault(p => p.ProductoId == productoId);

            if (item != null)
            {
                item.Cantidad += cantidad;
                item.SubTotal = item.Cantidad * item.Precio;
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    ProductoId = productoId,
                    NombreProducto = nombre, // Usamos la propiedad del modelo
                    Precio = precio,
                    Cantidad = cantidad,
                    SubTotal = precio * cantidad
                });
            }

            SaveCarrito(carrito);
            return Json(new { success = true, count = carrito.Sum(i => i.Cantidad) });
        }

        private List<DetalleVenta> GetCarrito()
        {
            var sessionData = HttpContext.Session.GetString("Carrito");
            if (string.IsNullOrEmpty(sessionData))
                return new List<DetalleVenta>();

            return JsonSerializer.Deserialize<List<DetalleVenta>>(sessionData) ?? new List<DetalleVenta>();
        }

        private void SaveCarrito(List<DetalleVenta> carrito)
        {
            var sessionData = JsonSerializer.Serialize(carrito);
            HttpContext.Session.SetString("Carrito", sessionData);
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarCompra()
        {
            var clienteIdStr = HttpContext.Session.GetString("ClienteId");
            if (string.IsNullOrEmpty(clienteIdStr))
            {
                return Json(new { success = false, message = "Debe iniciar sesión para comprar", redirect = Url.Action("Login", "AuthCliente") });
            }

            var carrito = GetCarrito();
            if (carrito == null || !carrito.Any())
            {
                return Json(new { success = false, message = "El carrito está vacío" });
            }

            int clienteId = int.Parse(clienteIdStr);
            var compra = new CompraVentaDTO
            {
                ClienteId = clienteId,
                Total = carrito.Sum(i => i.SubTotal),
                Detalles = carrito.Select(i => new DetalleVentaDTO
                {
                    ProductoId = i.ProductoId,
                    Cantidad = i.Cantidad,
                    Precio = i.Precio,
                    SubTotal = i.SubTotal
                }).ToList()
            };

            var result = await _ventaService.ProcesarVentaAsync(compra, ""); // Usamos token vacío si el API permite procesar sin token admin (o deberíamos manejar token cliente?)
            
            if (result.Success)
            {
                HttpContext.Session.Remove("Carrito");
                return Json(new { success = true, message = "¡Gracias por su compra! Su pedido ha sido procesado." });
            }
            else
            {
                return Json(new { success = false, message = "Error al procesar: " + result.Message });
            }
        }
        [HttpPost]
        public IActionResult EliminarDelCarrito(int productoId)
        {
            var carrito = GetCarrito();
            var item = carrito.FirstOrDefault(p => p.ProductoId == productoId);
            if (item != null)
            {
                carrito.Remove(item);
                SaveCarrito(carrito);
            }
            return Json(new { success = true, count = carrito.Sum(i => i.Cantidad) });
        }

        [HttpPost]
        public IActionResult LimpiarCarrito()
        {
            HttpContext.Session.Remove("Carrito");
            return Json(new { success = true, count = 0 });
        }
    }
}
