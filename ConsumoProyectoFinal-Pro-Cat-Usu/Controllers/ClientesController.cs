using ConsumoProyectoFinal_Pro_Cat_Usu.Models;
using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteService _service;
        public ClientesController(ClienteService clienteService)
        {
            _service = clienteService;
        }

        private string? Token => HttpContext.Session.GetString("Token");

        public async Task<IActionResult> Index()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var lista = await _service.GetClientesAsync(Token);
            return View(lista);
        }

        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.InsertarAsync(cliente, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var cliente = await _service.GetClienteAsync(id, Token);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cliente cliente)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            await _service.ActualizarAsync(cliente.ClienteId, cliente, Token);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (string.IsNullOrEmpty(Token)) return RedirectToAction("Index", "Usuario");
            var cliente = await _service.GetClienteAsync(id, Token);
            if (cliente == null) return NotFound();
            return View(cliente);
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
