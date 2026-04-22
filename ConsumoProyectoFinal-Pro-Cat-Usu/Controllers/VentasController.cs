using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class VentasController : Controller
    {
        private readonly VentaService _service;
        private readonly ClienteService _clienteService;
        private readonly ProductoService _productoService;
        private readonly DetalleVentaService _detalleService;

        public VentasController(VentaService service, ClienteService clienteService, ProductoService productoService, DetalleVentaService detalleService)
        {
            _service = service;
            _clienteService = clienteService;
            _productoService = productoService;
            _detalleService = detalleService;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var lista = await _service.GetVentasAsync(Token);
            return View(lista);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            
            var venta = await _service.GetVentaAsync(id, Token);
            if (venta == null) return NotFound();

            var detalles = await _detalleService.GetDetallesByVentaAsync(id, Token);
            ViewBag.Detalles = detalles;

            return View(venta);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var venta = await _service.GetVentaAsync(id, Token);
            if (venta == null) return NotFound();
            return View(venta);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.EliminarAsync(id, Token);
            return RedirectToAction("Index");
        }

        // --- MÓDULO PUNTO DE VENTA (CAJA) ---

        public async Task<IActionResult> Caja()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            ViewBag.Clientes = await _clienteService.GetClientesAsync(Token);
            ViewBag.Productos = await _productoService.GetProductosAsync(Token);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarCaja([FromBody] CompraVentaDTO compra)
        {
            if (string.IsNullOrEmpty(Token)) return Unauthorized(new { message = "Sesión caducada" });
            
            var result = await _service.ProcesarVentaAsync(compra, Token);
            if (result.Success)
            {
                return Ok(new { success = true, message = "Venta procesada con éxito y stock actualizado." });
            }
            return BadRequest(new { success = false, message = result.Message });
        }
    }
}
