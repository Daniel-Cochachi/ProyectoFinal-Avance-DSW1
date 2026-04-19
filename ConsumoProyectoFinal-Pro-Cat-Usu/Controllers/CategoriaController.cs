using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly CategoriaService _service;
        public CategoriaController(CategoriaService categoriaService) 
        {
            _service = categoriaService;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var lista = await _service.GetCategoriasAsync(Token);
            return View(lista);
        }

        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Categoria categoria)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.InsertarAsync(categoria, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var categoria = await _service.GetCategoriaAsync(id, Token);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Categoria categoria)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.ActualizarAsync(categoria.CategoriaId, categoria, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var categoria = await _service.GetCategoriaAsync(id, Token);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.EliminarAsync(id, Token);
            return RedirectToAction("Index");
        }
    }
}
