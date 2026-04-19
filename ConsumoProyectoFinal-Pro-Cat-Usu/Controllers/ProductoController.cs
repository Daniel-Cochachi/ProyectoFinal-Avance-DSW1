using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ProductoService productoService;
        private readonly CategoriaService categoriaService;

        public ProductoController(ProductoService productoservice, CategoriaService categoriaservice)
        {
            productoService = productoservice;
            categoriaService = categoriaservice;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var lista = await productoService.GetProductosAsync(Token);
            ViewBag.Categorias = await categoriaService.GetCategoriasAsync(Token);
            return View(lista);
        }

        public async Task<IActionResult> Create()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var categorias = await categoriaService.GetCategoriasAsync(Token);
            ViewBag.Categorias = categorias;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await productoService.InsertarAsync(producto, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var producto = await productoService.GetProductoAsync(id, Token);
            if (producto == null) return NotFound();

            var categorias = await categoriaService.GetCategoriasAsync(Token);
            ViewBag.Categorias = categorias;
            return View(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Producto producto)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await productoService.ActualizarAsync(producto.ProductoId, producto, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var producto = await productoService.GetProductoAsync(id, Token);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await productoService.EliminarAsync(id, Token);
            return RedirectToAction("Index");
        }
    }
}
