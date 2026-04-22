using ConsumoProyectoFinal_Pro_Cat_Usu.Service;
using Microsoft.AspNetCore.Mvc;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Controllers
{
    public class AuthClienteController : Controller
    {
        private readonly ClienteService _clienteService;
        private readonly UsuarioService _usuarioService;

        public AuthClienteController(ClienteService clienteService, UsuarioService usuarioService)
        {
            _clienteService = clienteService;
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Cliente cliente)
        {
            if (string.IsNullOrEmpty(cliente.Nombre) || string.IsNullOrEmpty(cliente.Email))
            {
                ViewBag.Error = "Nombre y Email son requeridos.";
                return View(cliente);
            }

            var success = await _clienteService.RegistrarAsync(cliente);
            if (success)
            {
                TempData["Success"] = "Registro exitoso. Ahora puedes iniciar sesión.";
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Error al registrar el cliente. Posiblemente el documento o email ya existen.";
            return View(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, string role)
        {
            if (role == "admin")
            {
                var admin = await _usuarioService.LoginAsync(email, password);
                if (admin != null && !string.IsNullOrEmpty(admin.token))
                {
                    HttpContext.Session.SetString("Token", admin.token);
                    HttpContext.Session.SetString("UsuarioNombre", "Administrador");
                    return RedirectToAction("Index", "Categoria");
                }
            }
            else
            {
                var cliente = await _clienteService.LoginClienteAsync(email, password);
                if (cliente != null)
                {
                    HttpContext.Session.SetString("ClienteId", cliente.ClienteId.ToString());
                    HttpContext.Session.SetString("ClienteNombre", cliente.Nombre ?? "");
                    return RedirectToAction("Index", "Tienda");
                }
            }

            ViewBag.Error = "Credenciales incorrectas para el perfil seleccionado.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Tienda");
        }
    }
}
