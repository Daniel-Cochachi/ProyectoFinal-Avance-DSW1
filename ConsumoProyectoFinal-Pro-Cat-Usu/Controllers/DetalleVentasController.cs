using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class DetalleVentasController : Controller
    {
        private readonly DetalleVentaService _service;
        
        public DetalleVentasController(DetalleVentaService service)
        {
            _service = service;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var lista = await _service.GetDetalleVentasAsync(Token);
            return View(lista);
        }
    }
}
