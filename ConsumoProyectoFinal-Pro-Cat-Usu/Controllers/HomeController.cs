using System.Diagnostics;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class HomeController : Controller
    {
        private readonly ProductoService _productoService;
        private readonly CategoriaService _categoriaService;
        private readonly VentaService _ventaService;
        private readonly ClienteService _clienteService;

        public HomeController(ProductoService productoService, CategoriaService categoriaService, 
                              VentaService ventaService, ClienteService clienteService)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
            _ventaService = ventaService;
            _clienteService = clienteService;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            
            var productos = await _productoService.GetProductosAsync(Token);
            var categorias = await _categoriaService.GetCategoriasAsync(Token);
            var ventas = (await _ventaService.GetVentasAsync(Token))?.ToList();
            var clientes = await _clienteService.GetClientesAsync(Token);

            ViewBag.TotalProductos = productos?.Count ?? 0;
            ViewBag.BajoStock = productos?.Count(p => p.Stock < 10) ?? 0;
            
            ViewBag.TotalClientes = clientes?.Count ?? 0;
            ViewBag.TotalVentasSuma = ventas?.Sum(v => v.Total) ?? 0;
            ViewBag.CantTransacciones = ventas?.Count ?? 0;
            
            // For a small chart:
            ViewBag.ProductosStock = productos?.Where(p => p.Stock > 0).OrderByDescending(p => p.Stock).Take(5).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
